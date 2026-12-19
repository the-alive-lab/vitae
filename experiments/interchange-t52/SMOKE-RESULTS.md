# T5.2 — Primeras medidas de humo: resultados y límites

**Fecha de ejecución:** 2026-12-19, 08:44 UTC.
**Fuente primaria:** GitHub Actions [run 50466785147](https://github.com/the-alive-lab/vitae/actions/runs/50466785147), artefacto `vitae-t52-smoke-results` ([descarga](https://github.com/the-alive-lab/vitae/actions/runs/50466785147/artifacts/17300713435)).
**Entorno reportado:** Ubuntu 26.04.1 LTS, x64, .NET 11.0.1, Release.
**Semilla:** 42. **Calentamiento:** 3 ciclos. **Repeticiones medidas por combinación:** **1**.
**Estado:** 648/648 combinaciones reconstruidas; pruebas de humo, NO benchmarking estadístico suficiente para elegir una solución.

La muestra se compone de cuatro casos: `small-event` y `multi-effect` en dos umbrales aproximados (256 B y 1024 B). El tamaño real puede exceder el umbral por el registro completo.

## Tamaño sin compresión, bytes

| Caso | JSON convencional | JSON abreviado | JSON posicional | MessagePack adaptador | CBOR adaptador |
| --- | ---: | ---: | ---: | ---: | ---: |
| small-event, umbral 256 B | 397 | 334 | 347 | 340 | 340 |
| multi-effect, umbral 256 B | 267 | 228 | 237 | 225 | 225 |
| small-event, umbral 1024 B | 1129 | 950 | 975 | 976 | 976 |
| multi-effect, umbral 1024 B | 1207 | 1032 | 1049 | 1033 | 1033 |

**Observación acotada:** en estos cuatro ejemplos, el menor tamaño sin comprimir lo obtienen JSON abreviado o los adaptadores binarios; la diferencia es mucho menor de lo que implicaría asumir un ganador universal.

## Mejor tamaño observado por compresor, bytes binarios

Cada celda selecciona el serializador de menor tamaño para esa **muestra concreta**; no son comparaciones con serializador fijo.

| Caso | Brotli Optimal | Brotli SmallestSize | Zstd 3 | GZip Optimal |
| --- | ---: | ---: | ---: | ---: |
| small-event, 256 B | 161 | 142 | 167 | 178 |
| multi-effect, 256 B | 172 | 149 | 182 | 189 |
| small-event, 1024 B | 184 | 166 | 204 | 217 |
| multi-effect, 1024 B | 207 | 183 | 225 | 237 |

Aquí Brotli SmallestSize produce archivos más pequeños; **no** se ha comprobado que sea la mejor opción considerando el tiempo o el consumo de batería. En el caso `small-event` de 1024 B, la medición del ciclo completo es de aproximadamente **1,39 ms** para la combinación JSON abreviado/Brotli SmallestSize frente a **0,053 ms** para JSON abreviado/Brotli Optimal. Se trata de una única medición, afectada también por las fases de serialización y verificación.

## Efecto de la codificación de transporte

Para el mismo payload de `small-event`, umbral 256 B, JSON abreviado + Brotli Optimal:

| Representación | Tamaño |
| --- | ---: |
| Binario | 161 bytes |
| Base64Url | 215 caracteres ASCII |
| Base45 | 242 caracteres ASCII |

Base45 tiene mayor longitud de texto, pero está diseñado para el **modo alfanumérico** de QR. La longitud sola no predice la capacidad efectiva ni la facilidad de escaneo. Para enlaces, Base64Url evita caracteres menos convenientes en URL. Los tamaños de URL completa y de QR real no se midieron.

## Interpretación

- Se verificó que todos los codificadores/decodificadores reconstruyen los datos del corpus de humo.
- La estructura de las muestras presenta **muchísima repetición**, por lo que las altas reducciones con compresión no deben extrapolarse a conocimiento real ni contenido poco compresible.
- La variante MessagePack utiliza conversión intermedia a JSON. Comparar su tiempo con un DTO binario optimizado sería incorrecto.
- Los tiempos reportados incorporan el roundtrip completo **incluida la comprobación estructural**; no son tiempos individuales por fase.
- Las medidas con una repetición no permiten atribuir diferencias pequeñas a los algoritmos.
- Ni WASM ni MAUI ni el coste de escaneo QR están verificados.

**Sin decisión definitiva:** los resultados son una primera comprobación de funcionamiento y de magnitudes, no evidencia suficiente para resolver T5.2.
