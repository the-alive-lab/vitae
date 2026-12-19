if ('serviceWorker' in navigator && isSecureContext) {
 try {
  await navigator.serviceWorker.register('./coi.js');
  await navigator.serviceWorker.ready;
  if (!navigator.serviceWorker.controller || !crossOriginIsolated) {
   if (!sessionStorage.getItem('vitae-pwa-reload')) {
    sessionStorage.setItem('vitae-pwa-reload','1');
    location.reload();
    await new Promise(()=>{});
   }
  } else sessionStorage.removeItem('vitae-pwa-reload');
 } catch(e) { console.warn('Service worker:',e); }
}
await Blazor.start();