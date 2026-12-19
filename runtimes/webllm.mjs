export async function load(c,log){
const m=await import('https://esm.run/@mlc-ai/web-llm@'+c.webllm);
const models=m.prebuiltAppConfig.model_list;const candidates=models.filter(x=>/qwen3[-_]?0\.6b/i.test(x.model_id));log('Available Qwen3 0.6B: '+candidates.map(x=>x.model_id).join(', '));
const id=models.some(x=>x.model_id===c.mlc)?c.mlc:candidates[0]?.model_id;if(!id)throw Error('No Qwen3 0.6B in this WebLLM version; change version/model in config.mjs');
const engine=await m.CreateMLCEngine(id,{initProgressCallback:p=>log(p.text)});log('Effective MLC model: '+id);
return {async infer(p,mark){let response='',usage=null;const stream=await engine.chat.completions.create({messages:[{role:'user',content:p+' /no_think'}],temperature:0,max_tokens:c.maxTokens,stream:true,stream_options:{include_usage:true}});for await(const chunk of stream){const s=chunk.choices?.[0]?.delta?.content;if(s){mark();response+=s}if(chunk.usage)usage=chunk.usage}return {response,output_tokens:usage?.completion_tokens??null,usage,model:id}},close:()=>engine.unload()};
}