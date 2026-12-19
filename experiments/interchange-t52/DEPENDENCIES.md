# T5.2 — Bibliotecas .NET y compatibilidad (investigación documental)

**Fecha:** 2026-12-19. **Compatibilidad efectiva WASM y MAUI pendiente de ensayos.**

| Candidato | Fuente / versión investigada | Razón de evaluación | Riesgo a verificar |
| --- | --- | --- | --- |
| System.Text.Json | Integrado con .NET 11 | Baseline sin nueva dependencia para JSON | manejo de versiones, metadatos y publicación AOT |
| System.IO.Compression | Integrado con .NET 11 | DEFLATE, ZLib, GZip y Brotli con niveles | tamaño del runtime, memoria y velocidad en WASM/MAUI |
| MessagePack | [4.1.1](https://www.nuget.org/packages/MessagePack/) | compacto, esquema explícito, source generation y Native AOT documentados | el adaptador presente usa `ConvertFromJson`/`ConvertToJson`; NO mide DTO tipados; validar trimming/AOT |
| System.Formats.Cbor | [11.0.1](https://www.nuget.org/packages/System.Formats.Cbor/) | formato binario abierto y API .NET para mapas/arrays | opciones de esquema, límites de lectura, publicación WASM/MAUI |
| ZstdSharp.Port | [0.8.8](https://www.nuget.org/packages/ZstdSharp.Port) | puerto C# de Zstandard, candidato si es viable en navegador | tamaño ensamblado, uso de unsafe, compilación AOT, memoria, rendimiento |
| Base45 | [RFC 9285](https://www.rfc-editor.org/rfc/rfc9285) | aprovechar modo QR alfanumérico | comportamiento del lector, porcentaje de escaneos, overhead |
| Base64Url | .NET built-in + normalización | fragmento de URL o transporte textual | longitud, copiado, integridad y manejo de caracteres |

**Aviso de seguridad (19 de diciembre de 2026):** [GHSA-jhxf-6qff-p2jg](https://github.com/advisories/GHSA-jhxf-6qff-p2jg), publicado en diciembre de 2026, identifica `System.Formats.Cbor 11.0.0` y `System.Text.Json 11.0.0` entre las versiones afectadas por denegación de servicio. Las revisiones `11.0.1` están corregidas. Este experimento referencia explícitamente CBOR 11.0.1; revisar las versiones efectivas del runtime/paquetes de la PWA publicada por separado. No atribuir una vulnerabilidad explotable a Vitae sin un análisis específico.

**Comparabilidad:** el coste de un adaptador JSON→MessagePack difiere del de un serializador binario tipado. Su resultado de tamaño conserva utilidad para la forma binaria, pero una comparación de rendimiento que pretenda generalizarlo sería engañosa. El prototipo CBOR también serializa desde árbol JSON. Una segunda realización podría codificar DTO sintéticos tipados para medir esa diferencia, sin convertirlos en contrato público.

**Criterio:** una TFM compatible reportada por NuGet significa que el paquete puede referenciarse; no demuestra funcionamiento en sandbox de navegador ni que se ejecute eficientemente en MAUI. Para WASM confirmar carga, ejecución, consumo y tamaño del paquete publicado, junto con PWA offline.
