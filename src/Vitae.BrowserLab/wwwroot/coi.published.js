self.importScripts('./service-worker-assets.js');
const prefix='vitae-shell-';
const cacheName=prefix+self.assetsManifest.version;
const base=new URL(self.registration.scope);
const assets=self.assetsManifest.assets.filter(a=>!/(coi(\.published)?\.js|service-worker-assets\.js)$/.test(a.url));
const urls=new Set(assets.map(a=>new URL(a.url,base).href));
self.addEventListener('install',e=>e.waitUntil((async()=>{
 const cache=await caches.open(cacheName);
 await cache.addAll(assets.map(a=>new Request(new URL(a.url,base),{integrity:a.hash,cache:'reload'})));
 await self.skipWaiting();
})()));
self.addEventListener('activate',e=>e.waitUntil((async()=>{
 for(const key of await caches.keys())if(key.startsWith(prefix)&&key!==cacheName)await caches.delete(key);
 await self.clients.claim();
})()));
self.addEventListener('fetch',e=>{
 const r=e.request;
 if(r.method!=='GET'||(r.cache==='only-if-cached'&&r.mode!=='same-origin'))return;
 e.respondWith((async()=>{
  const cache=await caches.open(cacheName);
  const key=r.mode==='navigate'&&new URL(r.url).origin===base.origin?new URL('index.html',base).href:r.url;
  const cached=urls.has(key)?await cache.match(key):undefined;
  return isolate(cached||await fetch(r));
 })());
});
function isolate(r){if(r.status===0)return r;const h=new Headers(r.headers);h.set('Cross-Origin-Opener-Policy','same-origin');h.set('Cross-Origin-Embedder-Policy','require-corp');return new Response(r.body,{status:r.status,statusText:r.statusText,headers:h});}