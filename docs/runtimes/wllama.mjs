import {chat} from '../config.mjs';
export async function load(c,log){
if(c.threads>1&&!crossOriginIsolated)throw Error('Multithreading requires cross-origin isolation');
const check=await fetch(c.gguf,{headers:{Range:'bytes=0-3'}});if(!check.ok)throw Error('GGUF HTTP '+check.status);const reader=check.body.getReader();let bytes=[];while(bytes.length<4){const r=await reader.read();if(r.done)break;bytes.push(...r.value.slice(0,4-bytes.length))}await reader.cancel();if(String.fromCharCode(...bytes)!=='GGUF')throw Error('Invalid GGUF magic');
const base='https://cdn.jsdelivr.net/npm/@wllama/wllama@'+c.wllama+'/esm/';const {Wllama}=await import(base+'index.js');
const w=new Wllama({'single-thread/wllama.wasm':base+'single-thread/wllama.wasm','multi-thread/wllama.wasm':base+'multi-thread/wllama.wasm'});
try{await w.loadModelFromUrl(c.gguf,{n_threads:c.threads,n_ctx:1024,n_batch:128,progressCallback:p=>log('GGUF '+JSON.stringify(p))});}catch(e){await w.exit().catch(()=>{});throw e}
return {async infer(p,mark){let n=0;const response=await w.createCompletion(chat(p),{nPredict:c.maxTokens,sampling:{temp:0},onNewToken:()=>{n++;mark()}});return {response,output_tokens:n}},close:()=>w.exit()};
}