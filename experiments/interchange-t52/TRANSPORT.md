# T5.2 — Evaluación preliminar de transporte (hipótesis y límites)

**Estado:** análisis documental, NO pruebas físicas ni selección de formato.
**Fecha:** 2026-12-19.

## Archivos

Preferir comparar directamente los bytes serializados/comprimidos; Base64Url y Base45 añaden tamaño sin aportar beneficios intrínsecos a un archivo binario. Un contenedor real necesitará cabecera de formato, versión, longitud máxima, integridad, controles de importación y eventualmente cifrado autenticado. No implicar que exportar eventos equivale a exportar un historial inmutable ni que todas las proyecciones deben transferirse.

## QR

La [tabla oficial de DENSO WAVE](https://www.qrcode.com/en/about/version.html) establece para el QR versión 40 los siguientes máximos **teóricos**:

| ECC | Modo binario (bytes) | Modo alfanumérico (caracteres) | Base45: bytes teóricos aproximados |
| --- | ---: | ---: | ---: |
| L | 2953 | 4296 | 2864 |
| M | 2331 | 3391 | 2260 |
| Q | 1663 | 2420 | 1613 |
| H | 1273 | 1852 | 1234 |

La aproximación Base45 usa 3 caracteres por cada 2 bytes. No descuenta identificador de formato, identificador de transferencia, número de fragmento, conteo total, integridad, cifrado ni otros encabezados. Puede existir una diferencia menor de 1 byte por redondeos.

[Base45, RFC 9285](https://www.rfc-editor.org/rfc/rfc9285) está pensado para el modo alfanumérico QR; no debe elegirse por su longitud textual aislada ni utilizarse como codificación universal. Comparar en la práctica con QR binario: el lector/cámara puede tolerarlos de modo diferente.

Un QR versión 40 tiene 177 × 177 módulos; acercarse al máximo teórico puede producir una experiencia difícil de escaneo. No concluir capacidad utilizable hasta medir porcentaje de decodificaciones y latencia con cámaras de desktop y Android, iluminación, tamaño de imagen y ECC declarados.

Para fragmentación de un payload final de `N` bytes con capacidad neta práctica `C`, el número de códigos sería `ceil(N/C)`; el supuesto `C` debe medirse y descontar encabezados. La viabilidad de QR animado o secuencias manuales está **pendiente**.

## Enlaces autocontenidos

Un `#fragment` no se envía al servidor HTTP como parte de la petición según [MDN](https://developer.mozilla.org/en-US/docs/Web/URI/Reference/Fragment). Eso **no** constituye cifrado ni garantiza aislamiento frente a scripts de la aplicación, extensiones, historial local, captura de pantalla, portapapeles o aplicaciones destinatarias del enlace.

El [Mermaid Live Editor](https://github.com/mermaid-js/mermaid-live-editor/blob/develop/src/lib/util/serde.ts) usa `pako:Base64Url(deflate(UTF8(JSON)))` y admite `base64:` como alternativa. Vitae debe medir su propia estructura y sus necesidades de privacidad; no copiar su formato directamente.

La longitud a medir será `UTF8(urlBase + '#' + prefijo + payloadCodificado)`, expresada en caracteres y bytes. Medir navegadores y mensajería reales: preservación del fragmento, abrir aplicación instalada versus pestaña, importación completamente local, fallos y límites prácticos. No existen aún esas mediciones.

## Seguridad

La secuencia probable para contenido confidencial es **serialización → compresión → cifrado autenticado → codificación de transporte**, después del consentimiento explícito de compartir. El cifrado necesita metadatos, nonce, etiqueta y estrategia de gestión de claves: añaden bytes y riesgos operativos que el benchmark actual no mide.

Todo importador deberá limitar bytes recibidos, expansión descomprimida, profundidad, número de entidades, recursos temporales y consistencia del contrato. Las garantías semánticas de borrado definitivo requieren una política de las copias ya exportadas: el receptor no puede asumir que eliminar localmente borra copias ajenas.

## Siguiente evidencia requerida

1. Repeticiones desktop del corpus completo.
2. Ensayos en Blazor WASM y MAUI para compatibilidad y rendimiento.
3. Generar QR de versiones pequeñas/medianas (no únicamente máximo) y efectuar escaneos reales.
4. Compartir enlaces entre diferentes navegadores y mensajerías, con y sin red.
5. Simular cifrado autenticado, registrar cabecera y sobrecoste real.
6. Recomendar formatos diferenciados sin fusionar requisitos de archivo, QR y URL.
