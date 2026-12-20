#!/usr/bin/env python3
"""Reconstruct published data and rankings without rerunning inference or grading."""
import argparse, collections, csv, gzip, json, statistics as st
from pathlib import Path
parser=argparse.ArgumentParser(description=__doc__)
parser.add_argument('--out', type=Path, default=Path('derived'))
out=parser.parse_args().out
out.mkdir(parents=True,exist_ok=True)
root=Path(__file__).resolve().parent
parts=sorted(root.glob('evaluations-*.jsonl.gz'))
assert len(parts)==6
data=b''.join(gzip.decompress(p.read_bytes()) for p in parts)
rows=[json.loads(line) for line in data.splitlines()]
assert len(rows)==len({x['run_id'] for x in rows})==3456
assert len({x['case_id'] for x in rows})==64
assert len({x['tag'] for x in rows})==18
counts=collections.Counter((x['case_id'],x['tag']) for x in rows)
assert len(counts)==64*18 and set(counts.values())=={3}
(out/'evaluations.jsonl').write_bytes(data)
def save_csv(path,data):
 with open(path,'w',encoding='utf-8-sig',newline='') as f:
  w=csv.DictWriter(f,fieldnames=list(data[0]));w.writeheader();w.writerows(data)
save_csv(out/'evaluations.csv',rows)
def summarize(a):
 co=collections.Counter(x['grade'] for x in a); n=len(a)
 cases=collections.defaultdict(list)
 for x in a:cases[x['case_id']].append(x)
 base=sum(x['estimated_creation_from_scratch_seconds'] for x in a)
 return dict(n=n,**{k:co[k] for k in 'AKBCDF'},score=round(st.mean(x['ordinal_quality_score'] for x in a),2),DF_pct=round(100*(co['D']+co['F'])/n,2),A_pct=round(100*co['A']/n,2),wall_median=round(st.median(x['wall_seconds'] for x in a),2),tps_median=round(st.median(x['generation_tps'] for x in a),2),verify_mean=round(st.mean(x['estimated_verification_seconds'] for x in a),2),correction_mean=round(st.mean(x['estimated_correction_seconds'] for x in a),2),manual_mean=round(base/n,2),assisted_mean=round(st.mean(x['estimated_assisted_seconds'] for x in a),2),savings_pct=round(100*(1-sum(x['estimated_assisted_seconds'] for x in a)/base),2),savings_without_inference_pct=round(100*(1-sum(x['estimated_verification_seconds']+x['estimated_correction_seconds'] for x in a)/base),2),truncated=sum(x['truncated'] for x in a),cases=len(cases),cases_any_DF=sum(any(x['grade'] in 'DF' for x in b) for b in cases.values()),cases_all_AB=sum(all(x['grade'] in 'AB' for x in b) for b in cases.values()),cases_all_AKB=sum(all(x['grade'] in 'AKB' for x in b) for b in cases.values()))
rank=[]; case_rows=[]
for scope,selected in [('summary',[x for x in rows if x['task']=='summary']),('translation_es-en',[x for x in rows if x['case_id'].startswith('T') and x['source_language']=='es']),('translation_en-es',[x for x in rows if x['case_id'].startswith('T') and x['source_language']=='en']),('translation_all',[x for x in rows if x['case_id'].startswith('T')]),('all',rows)]:
 print(scope,summarize(selected))
 by=collections.defaultdict(list)
 for x in selected:by[x['tag']].append(x)
 assert len(by)==18 and len({len(a) for a in by.values()})==1
 for i,(k,a) in enumerate(sorted(by.items(),key=lambda p:-st.mean(x['ordinal_quality_score'] for x in p[1])),1):
  rank.append(dict(scope=scope,rank=i,tag=k,**summarize(a)))
  if i<=3 or (scope=='summary' and 'lfm2.5-350m:q4' in k):print(i,k,summarize(a))
 if scope in ('summary','translation_es-en','translation_en-es'):
  bycase=collections.defaultdict(list)
  for x in selected:bycase[x['case_id']].append(x)
  for c,a in sorted(bycase.items()):
   assert len(a)==54
   case_rows.append(dict(scope=scope,case_id=c,input=a[0]['input'],reference=a[0]['reference'],**summarize(a)))
save_csv(out/'ranking.csv',rank)
save_csv(out/'ranking-by-case.csv',case_rows)
print('worst cases',[(x['case_id'],x['score'],x['D']+x['F']) for x in sorted(case_rows,key=lambda x:x['score'])[:10]])
print('distinct case/output',len({(x['case_id'],x['response']) for x in rows}))
