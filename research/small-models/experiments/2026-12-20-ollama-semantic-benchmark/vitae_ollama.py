#!/usr/bin/env python3
"""Vitae local semantic benchmark. Python 3.10+, standard library only."""
import argparse, csv, datetime, hashlib, json, os, pathlib, platform, time, urllib.request, urllib.error
BASE='http://127.0.0.1:11434'
CORPUS='https://raw.githubusercontent.com/the-alive-lab/vitae/6b976cdc4feb0c52a3f223a4d9c98c8beab21134/research/small-models/corpus/v1.json'
def request(path, data=None, timeout=1800):
    req=urllib.request.Request(BASE+path, data=None if data is None else json.dumps(data).encode(), headers={'Content-Type':'application/json'})
    with urllib.request.urlopen(req, timeout=timeout) as r: return json.load(r)
def digest(x): return hashlib.sha256(json.dumps(x,sort_keys=True,ensure_ascii=False).encode()).hexdigest()
def append(path,row):
    with path.open('a',encoding='utf-8') as f:
        f.write(json.dumps(row,ensure_ascii=False)+'\n'); f.flush(); os.fsync(f.fileno())
def rows(path):
    if path.exists():
        with path.open(encoding='utf-8') as f:
            for line in f:
                try: yield json.loads(line)
                except json.JSONDecodeError: continue

def rate(n,ns): return n*1e9/ns if isinstance(n,(int,float)) and ns else None

def main():
    global BASE
    p=argparse.ArgumentParser(description=__doc__)
    p.add_argument('--manifest',default=str(pathlib.Path(__file__).with_name('models_ollama.json'))); p.add_argument('--corpus',default='corpus.json'); p.add_argument('--out',default='vitae-ollama-results'); p.add_argument('--host',default=BASE); p.add_argument('--pull',action='store_true',default=True); p.add_argument('--no-pull',dest='pull',action='store_false'); p.add_argument('--threads',type=int,default=min(4,os.cpu_count() or 1)); p.add_argument('--smoke',action='store_true'); p.add_argument('--limit',type=int); p.add_argument('--repetitions',type=int,default=3); p.add_argument('--temperature',type=float,default=0.2); p.add_argument('--context',type=int,default=2048); p.add_argument('--max-tokens',type=int,default=256); p.add_argument('--inventory',action='store_true'); p.add_argument('--timeout',type=int,default=1800)
    a=p.parse_args(); BASE=a.host.rstrip('/'); out=pathlib.Path(a.out); out.mkdir(parents=True,exist_ok=True)
    version=request('/api/version'); installed={x['name']:x for x in request('/api/tags')['models']}
    if a.inventory:
        print(json.dumps(installed,indent=2)); return
    cp=pathlib.Path(a.corpus)
    if not cp.exists():
        with urllib.request.urlopen(CORPUS,timeout=60) as r: cp.write_bytes(r.read())
    corpus=json.loads(cp.read_text(encoding='utf-8')); cases=corpus['cases']; ch=digest(corpus)
    manifest=json.loads(pathlib.Path(a.manifest).read_text(encoding='utf-8')); models=manifest['models']; results=out/'results.jsonl'; errors=out/'errors.jsonl'
    done={r['run_id'] for r in rows(results) if r.get('status')=='ok'}
    opts={'temperature':a.temperature,'num_ctx':a.context,'num_predict':a.max_tokens,'num_thread':a.threads}
    env={'ollama_version':version,'platform':platform.platform(),'processor':platform.processor(),'cpu_count':os.cpu_count()}
    for m in models:
        tag=m.get('ollama_tag'); name=m['checkpoint']
        if not tag:
            append(errors,{'checkpoint':name,'status':'unconfigured','reason':'No verified Ollama tag or local import configured','requested_precision':m.get('precision')}); continue
        try:
            if tag not in installed and tag+':latest' not in installed:
                if not a.pull: raise RuntimeError('Not installed; use --pull or import locally')
                request('/api/pull',{'model':tag,'stream':False},timeout=a.timeout)
                installed={x['name']:x for x in request('/api/tags')['models']}
            actual=installed.get(tag) or installed.get(tag+':latest')
            if not actual: raise RuntimeError('Cannot resolve installed model digest')
            show=request('/api/show',{'model':tag}); details=show.get('details',{}); quant=details.get('quantization_level'); expected=m.get('precision')
            if expected and not (str(quant).upper().startswith(expected.upper()) or expected.upper()=='FP16' and quant=='F16' or expected.upper()=='FP32' and quant=='F32'):
                raise RuntimeError(f'Precision mismatch: expected {expected}, got {quant}')
        except Exception as e:
            append(errors,{'checkpoint':name,'tag':tag,'requested_precision':m.get('precision'),'status':'setup_error','error':str(e)}); print('SKIP',tag,str(e),flush=True); continue
        selected=[c for c in cases if c['task'] in m.get('tasks',['summary','translation']) and (not m.get('directions') or c['task']=='summary' or c['source_language']+'-'+c['target_language'] in m['directions'])]
        if a.smoke:
            selected=[next(c for c in selected if c['task']=='summary'),next(c for c in selected if c['task']=='translation' and c['source_language']=='es'),next(c for c in selected if c['task']=='translation' and c['source_language']=='en')]
        if a.limit: selected=selected[:a.limit]
        for c in selected:
            instruction='Resume el párrafo en español de forma concisa y fiel, sin añadir información. Devuelve solo el resumen.' if c['task']=='summary' else f"Translate the paragraph into {'Spanish' if c['target_language']=='es' else 'English'}. Preserve all meaning and details. Return only the translation."
            prompt=instruction+'\n\n'+c['input']; prompt=m.get('prompt_template','{prompt}').replace('{prompt}',prompt)
            for rep in range(1,(1 if a.smoke else a.repetitions)+1):
                options={**opts,'seed':1000+rep}; payload={'model':tag,'prompt':prompt,'stream':False,'options':options,'keep_alive':'5m'}
                if 'think' in m: payload['think']=m['think']
                if m.get('raw'): payload['raw']=True
                rid=digest([ch,c['id'],name,actual['digest'],payload,rep,version]);
                if rid in done: continue
                row={'run_id':rid,'timestamp':datetime.datetime.now(datetime.timezone.utc).isoformat(),'corpus_sha256':ch,'case':c,'checkpoint':name,'tag':tag,'model_digest':actual['digest'],'requested_precision':expected,'actual_precision':quant,'model_details':details,'model_info':show.get('model_info'),'template':show.get('template'),'environment':env,'repetition':rep,'request':payload}
                start=time.perf_counter()
                try:
                    r=request('/api/generate',payload,timeout=a.timeout); row.update(status='ok',backend='ollama',response=r.get('response',''),thinking=r.get('thinking'),raw_response=r,prefill_tps=rate(r.get('prompt_eval_count'),r.get('prompt_eval_duration')),generation_tps=rate(r.get('eval_count'),r.get('eval_duration')),truncated=r.get('done_reason')=='length',wall_seconds=time.perf_counter()-start); append(results,row); done.add(rid); print(tag,c['id'],rep,row['generation_tps'],flush=True)
                except Exception as e:
                    row.update(status='inference_error',error=str(e),wall_seconds=time.perf_counter()-start); append(errors,row); print(tag,c['id'],str(e),flush=True)
        try: request('/api/generate',{'model':tag,'keep_alive':0},timeout=60)
        except Exception: pass
    fields=['run_id','checkpoint','tag','model_digest','actual_precision','case_id','task','repetition','input','reference','response','thinking','prefill_tps','generation_tps','prompt_tokens','output_tokens','total_duration_ns','load_duration_ns','wall_seconds','truncated']
    with (out/'index.csv').open('w',encoding='utf-8-sig',newline='') as f:
        w=csv.DictWriter(f,fieldnames=fields); w.writeheader()
        for r in rows(results):
            c=r['case']; raw=r['raw_response']; v={k:r.get(k) for k in fields}; v.update(case_id=c['id'],task=c['task'],input=c['input'],reference=c['reference'],prompt_tokens=raw.get('prompt_eval_count'),output_tokens=raw.get('eval_count'),total_duration_ns=raw.get('total_duration'),load_duration_ns=raw.get('load_duration')); w.writerow(v)
if __name__=='__main__': main()
