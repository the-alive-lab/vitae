# Vitae — T5.2: intercambio experimental (primera iteración)

**Estado:** implementación experimental persistida; **compilación y smoke test de 648/648 combinaciones exitosos** en GitHub Actions (run 50466514536). No se ha ejecutado aún el corpus completo ni las pruebas WASM/MAUI. El SDK .NET está ausente del entorno local de autoría; la evidencia de ejecución proviene de CI.

## Objetivo

Comparar tamaños y costes de ida y vuelta para corpus sintéticos, preservando el contenido equivalente. Este experimento **no** fija el contrato de eventos, el almacenamiento ni la tecnología de intercambio de Vitae. La fuente del dominio permanece en [docs/domain](../../docs/domain).

## Ejecutar

Requiere SDK .NET 11:

```bash
dotnet run --project experiments/interchange-t52/Vitae.Interchange.Bench.csproj -c Release -- 9 results
```

Prueba reducida inicial (1 repetición medida, tamaños 256 B y 1024 B, dos categorías):

```bash
dotnet run --project experiments/interchange-t52/Vitae.Interchange.Bench.csproj -c Release -- 1 quick-results 256,1024 small-event,multi-effect
```

Parámetros posicionales: (1) repeticiones medidas, por defecto 9; (2) carpeta de resultados, por defecto `results`; (3) tamaños separados por comas; (4) categorías separadas por comas. Cada combinación recibe 3 ejecuciones de calentamiento. El corpus usa semilla fija 42. Registrar carga de CPU, temperatura, alimentación, navegador, OS, versión de .NET y SHA de Git en cada corrida controlada.

## Estado de cobertura

| Dimensión | Presente | Pendiente |
|---|---|---|
| Serialización | JSON identado, minificado, abreviado y posicional etiquetado, MessagePack (adaptador desde JSON), CBOR (árbol JSON) | Comparación con serialización binaria tipada y evolución de contrato |
| Compresión | Ninguna, DEFLATE, ZLib, GZip y Brotli (Optimal), Brotli Fastest/SmallestSize, Zstandard niveles 3/9 vía ZstdSharp.Port | otros niveles, restricciones de memoria y verificación WASM/MAUI |
| Transporte | bytes, Base64Url, Base45 RFC 9285 | capacidades/lecturas QR y URLs reales |
| Corpus | nueve familias, siete tamaños, semilla fija | corpus más semántico y control explícito de compresibilidad |
| Validación | ida/vuelta semántica y límite de descompresión | mutaciones, evolución de contrato, interoperabilidad |
| Métricas | bytes por etapa, tiempo total mediana/p95, asignación | medición aislada por fase, energía, WASM/MAUI |
| Entornos | código fuente portable | ejecución desktop, Blazor WASM y MAUI |

Los tamaños de referencia son **umbrales aproximados**, pues cada muestra se compone de elementos completos y puede superar el umbral. JSON posicional utiliza una etiqueta explícita `@map` para no confundir un objeto con un array del dominio; esa sobrecarga también se mide. La variante `json-short` utiliza diccionario estático **solo del experimento**, no un esquema publicado.

## Protocolo de validación

1. `dotnet build ... -c Release` y prueba reducida; solucionar problemas reales de compilación antes de atribuir verificaciones.
2. Inspeccionar `quick-results/results.json`: todos los registros deben declarar `verified: true`. Cualquier error invalida esa combinación.
3. Ejecutar corpus completo tres veces con configuración idéntica y en orden reordenado, registrando condiciones y revisiones.
4. Comparar resultados y producir tablas por tamaño/categoría/serializador/compresor/transporte. Interpretar `median_ms` y `p95_ms` como **ciclo completo con comprobación de igualdad**, no como suma de mediciones independientes. El benchmark registra asignaciones por hilo; no equivale al pico total de memoria.
5. Ejecutar después en navegador y MAUI; no dar por supuesta la compatibilidad de bibliotecas o la equivalencia de mediciones entre runtimes.

`results.json` y `results.csv` se generan localmente. No almacenar información personal real ni subir resultados que la contengan.

## Descubrimientos documentales

- [Conservación e integridad histórica](../../docs/domain/knowledge-conservation.md) contempla historial transversal, intervención explícita y eliminación definitiva: un log perpetuo e inmutable **no es un requisito**.
- [Coherencia de trayectorias](../../docs/domain/trajectory-consistency.md) exige ascendencia semántica estricta y consolidación de cambios dependientes; el corpus simula relaciones, no impone esquema.
- [Responsabilidades y límites](../../docs/domain/scope.md) prohíbe que Alive Lab almacene conocimiento personal de usuarios. Fragmentos de URL y códigos QR contienen material que puede ser expuesto sin cifrado.
- [Mermaid Live Editor serde.ts](https://github.com/mermaid-js/mermaid-live-editor/blob/develop/src/lib/util/serde.ts) usa JSON.stringify → TextEncoder → pako.deflate nivel 9 → Base64 URL-safe, prefijo `pako:`; admite `base64:` sin compresión como alternativa. Es antecedente, no óptimo establecido.
- [MessagePack para C#](https://www.nuget.org/packages/MessagePack/) y [System.Formats.Cbor](https://www.nuget.org/packages/System.Formats.Cbor/) son candidatos para pruebas; su carga, trimming y compatibilidad efectiva en Blazor/MAUI no están verificadas. Consultar versiones y avisos de seguridad antes de incorporarlos.
- [RFC 9285](https://www.rfc-editor.org/rfc/rfc9285) define Base45 para codificación QR alfanumérica; el menor número de bits por carácter QR no permite inferir desempeño de escaneo sin medirlo.

## Restricciones técnicas y de seguridad

Los importadores reales deben incorporar límites de tamaño comprimido/descomprimido, profundidad estructural, recuento de eventos, tiempos, identificadores, hashes, versión de formato y reglas de importación idempotente. El límite de expansión del benchmark es una defensa experimental simple, **no una implementación de importador seguro**.

Comprimir **antes** de cifrar. Base64Url y Base45 no son cifrado. Para enlaces, no asumir que todo contenido en `#fragment` permanece invisible a historial local, extensiones, capturas, analíticas del lado cliente, portapapeles o al compartir la URL.

## Continuidad T5.2

Conservar como pendientes: ejecutar la compilación, añadir binarios y niveles de compresión, medición por etapa, QR real, enlaces entre navegadores, versiones y cifrado autenticado. La selección de formato pertenece a una decisión posterior informada por evidencia.

### Primera evidencia automatizada

- Run inicial [50466399598](https://github.com/the-alive-lab/vitae/actions/runs/50466399598): 240/240 combinaciones JSON verificadas.
- Run ampliado [50466514536](https://github.com/the-alive-lab/vitae/actions/runs/50466514536): 360/360 combinaciones, incluyendo MessagePack y CBOR, compilación Release y roundtrip exitosos.
- Ambos usan 256 y 1024 bytes aproximados con categorías `small-event` y `multi-effect` y una repetición medida: **son pruebas de humo, no recomendaciones de velocidad ni tamaño generalizable**.
- La biblioteca MessagePack aquí parte de JSON intermedio; su medición de CPU no caracteriza la serialización de DTO tipados ni su viabilidad AOT. Para CBOR se codifica el árbol JSON; no el contrato final de eventos.

- Tercera prueba [50466785147](https://github.com/the-alive-lab/vitae/actions/runs/50466785147): **648/648** combinaciones, incluyendo ZstdSharp.Port 0.8.8 y niveles alternativos de Brotli; compilación y roundtrip exitosos.
- La descompresión Zstd de este benchmark no limita la asignación *antes* de descomprimir; por ello el codec experimental **no puede reutilizarse como importador de entradas no confiables** sin endurecimiento específico.
- Una matriz extensa está configurada en [GitHub Actions](https://github.com/the-alive-lab/vitae/actions/workflows/interchange-t52-full.yml); consultar ejecución y artefactos antes de atribuir resultados estadísticos.
