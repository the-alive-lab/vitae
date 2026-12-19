# Handoff — Vitae / Semantic Pressure T5.2

**Fecha:** 2026-12-19
**Responsable:** Limen — Development
**Origen:** Bootstrap de evaluación experimental de formatos de intercambio.
**Destino:** Continuación de experimento y posterior reincorporación de evidencia a Semantic Pressure T5.2.
**Rama:** `experiment/t5-2-interchange-benchmark`, iniciada desde `main`.
**Punto de referencia inicial:** `301f866c4ce4673cf00325f21fa353f514ddfeab`. El HEAD experimental ha avanzado; consultar la rama antes de continuar.
**Main:** no modificado por esta ejecución; ninguna integración autorizada.

## Propósito y límites

Investigar formatos de transferencia para bases consolidadas y eventos incrementales de Vitae, sin fijar contratos, bibliotecas ni decisiones definitivas. Los mecanismos candidatos son archivo, QR y enlace autocontenido. No se requieren conexión directa entre dispositivos ni servidores de Alive Lab que almacenen datos personales. El corpus debe permanecer sintético.

## Fuentes consultadas

- `docs/domain/knowledge-conservation.md`: el historial transversal se reconstruye con eventos; permite intervención explícita y eliminación definitiva dentro del alcance autorizado.
- `docs/domain/trajectory-consistency.md`: una trayectoria derivada tiene un único antecedente semántico y las modificaciones dependientes se consolidan juntas.
- `docs/domain/representation-behavior.md`: separar trayectoria, representación semántica y materialización.
- `docs/domain/scope.md`: autonomía local y prohibición de almacenar conocimiento personal en Alive Lab.
- `docs/domain/vocabulary.md` y `docs/domain/continuity-path.md`: corpus no debe reducir dominio a un CV o suponer un esquema de almacenamiento.
- Mermaid Live Editor `src/lib/util/serde.ts`: `JSON.stringify`, UTF-8, `pako.deflate(level:9)`, Base64URL y prefijo `pako:`; alternativa `base64:`. Referente técnico, no decisión de Vitae.
- RFC 9285 para Base45, candidato para modo QR alfanumérico.
- NuGet MessagePack y System.Formats.Cbor identificados como candidatos de investigación; compatibilidad WASM/MAUI y seguridad quedan pendientes de validar.

## Realizado y persistido

- Creada rama independiente y carpeta `experiments/interchange-t52`.
- `Program.cs` y `BinaryCodecs.cs`: corpus determinista con 9 categorías y 7 umbrales; JSON indentado, minificado, nombres abreviados y posicional etiquetado, MessagePack y CBOR; compresión none/DEFLATE/ZLib/GZip/Brotli y Zstandard (niveles 3 y 9); transporte bytes/Base64Url/Base45; ida/vuelta semántica obligatoria por combinación; límite experimental de expansión; mediana y p95 del ciclo completo, bytes por etapa y asignaciones por hilo; exporta JSON/CSV.
- `Vitae.Interchange.Bench.csproj`: consola net11.0, MessagePack 4.1.1, CBOR 11.0.1 (versión corregida ante GHSA-jhxf-6qff-p2jg) y ZstdSharp.Port 0.8.8.
- `README.md`: procedimiento, alcance exacto, limitaciones, seguridad y pendientes.
- `.github/workflows/interchange-t52.yml`: compila en SDK 11, ejecuta matriz reducida, falla ante errores de roundtrip y sube artefactos de resultados.

## Verificación y evidencia

- Confirmada por conector GitHub la persistencia de archivos y la creación de la rama.
- Verificado documentalmente el funcionamiento de Mermaid `serde.ts` y las fuentes del dominio en `main`.
- **Compilación C#: verificada en GitHub Actions**, no localmente: entorno de autoría sin SDK. La prueba de humo inicial **240/240** (run `50466399598`) y la ampliada **360/360** (run `50466514536`) y la tercera **648/648** (run `50466785147`) finalizaron con equivalencia satisfactoria. Existen artefactos brutos JSON/CSV en Actions, pero sus medidas de una repetición no bastan para seleccionar formatos.
- Comprobación de primera y segunda matriz confirmada por logs de Actions; consultar los runs citados y sus artefactos antes de analizar magnitudes.
- **No probado:** WASM, MAUI, compatibilidad binaria, tamaños QR, escaneo, URLs compartidas, cifrado, niveles de compresión alternativos.
- **Aceptación humana y decisión arquitectónica:** pendientes.

## Limitaciones conscientes de la iteración

- Prioriza primera prueba reproducible antes de incorporar dependencias externas.
- Corpus ilustra relaciones y efectos, no define evento real. Los umbrales son aproximados y pueden excederse por unidad de registro.
- Zstandard 3/9 y Brotli Fastest/SmallestSize están incorporados en la matriz, con roundtrip verificado para subconjunto. MessagePack y CBOR se han incorporado como adaptadores sobre árbol JSON; aún no representan una comparación de DTO tipados ni de compatibilidad con WASM/MAUI.
- `median_ms` y `p95_ms` incorporan serialización, compresión, codificación, reversión **y comprobación estructural**; no son mediciones aisladas por etapa. Los bytes sí se registran por etapa.
- Base45 tiene recargo textual, pero optimización por modo QR debe verificarse generando QR físicos a igualdad de nivel de corrección de errores.
- El experimento protege parcialmente frente a descompresión sin límites, pero no es un importador endurecido.
- Versionado, confidencialidad, intervención histórica y borrado semántico requieren experimentos específicos.

## Próximos pasos, en orden

1. Descargar y analizar `results.json` de los runs `50466399598` y `50466514536`. Primera acción ejecutable.
2. Recuperar artefactos `quick-results` y exigir 100% de equivalencia; si falta evidencia, no marcar verificado.
3. Ejecutar corpus completo en desktop bajo condiciones registradas y repetir con orden reconfigurado.
4. Incorporar MessagePack y CBOR tras evaluar versiones/compatibilidad. Añadir Zstandard y niveles cuando sean viables, sin esconder exclusiones.
5. Separar tiempos por fase, calibrar repeticiones y controlar sesgo por orden, calentamiento, GC y tamaño.
6. Ejecutar subconjuntos idénticos en Blazor WASM y MAUI; registrar restricciones y fallas con evidencia.
7. Generar QR reales y URLs autocontenidas; evaluar tasa de éxito de escaneo, longitud, fragmentos, cliente desconectado y exposición de información.
8. Producir tablas comparativas, recomendaciones **condicionales** por transporte y handoff final a Semantic Pressure T5.2.

## Criterio de cierre

Solo cerrar tras mediciones reales, roundtrip equivalente, reproducibilidad, límites explícitos y evaluación diferenciada para archivos, QR y enlaces. Ninguna decisión definitiva de formato se encuentra autorizada por este handoff.

## Actualización de pruebas

- Run [50466785147](https://github.com/the-alive-lab/vitae/actions/runs/50466785147) sobre implementación ampliada: **648/648** roundtrips y compilación correctos. Se ensayaron dos tamaños pequeños, dos categorías y una repetición medida por combinación.
- Matriz completa anterior: [50466593191](https://github.com/the-alive-lab/vitae/actions/runs/50466593191); matriz completa con Zstd y niveles: [50466785179](https://github.com/the-alive-lab/vitae/actions/runs/50466785179). Su conclusión y resultados requieren revisión al retomarse.
- Seguridad: el adaptador de Zstandard del benchmark descomprime antes de comprobar el tamaño final, por lo que **no está listo para importar datos externos**. No reutilizar sin mecanismo estricto de limitación.
