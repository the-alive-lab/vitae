# Vitae — Benchmark semántico local: cierre de evaluación

Fecha: 20 de diciembre de 2026. Proyecto: Vitae, Alive Lab. Evaluación: Limen — Development.

## Alcance y procedencia

Fuente results(1).jsonl; SHA-256 cf1936571c7305522945b160e59cfb0417dea7f1c746195f1e1349a83db18c03. Corpus SHA-256 9ac5ce736d00d81dcd768d462e76390d8ab43c483927bcd4a13766e45ee2061a.

3.456 ejecuciones únicas verificadas frente a la fuente (sin faltantes ni duplicados), 64 casos, 18 configuraciones de siete modelos base, tres repeticiones por configuración/caso; 1.872 pares caso/respuesta textual distintos. Resumen: 32 casos; traducción: 16 ES→EN y 16 EN→ES. Todas las ejecuciones originales tienen estado ok. Ollama 0.40.22, Windows, ocho CPU lógicas según entorno registrado; solicitud de ejemplo: cuatro hilos, contexto 2048, límite 256 tokens, temperatura 0,2; las métricas de ejecución pertenecen a ese PC y a las solicitudes registradas, no a teléfonos. No se amplía la cobertura a modelos no presentes en la fuente.

Último bloque T23–T32: 540 inferencias, 326 pares caso/respuesta distintos, 105 A, 107 B, 18 C, 229 D y 81 F; 48,9 puntos y 3,6% de ahorro estimado.

## Método

Juicio cualitativo asistido por un único evaluador de IA, en seis bloques, contrastando entrada, referencia, hechos requeridos, salida, idioma, restricciones y utilidad. Respuestas textualmente idénticas dentro del mismo caso comparten adjudicación; la medición se conserva por ejecución. A=100 fiel y útil; K=100 copia o paráfrasis casi literal (solo resumen); B=85 ajuste menor; C=60 omisión material; D=25 distorsión grave; F=0 inutilizable. Puntaje ordinal, no exactitud porcentual. Para las salidas largas manifiestamente fallidas fue suficiente inspeccionar el fragmento inicial; no se puntuaron dimensiones independientes. Algunos juicios D/F y B/C son limítrofes. No hay revisión humana independiente ni evaluación ciega.

Estimaciones humanas en segundos: creación = 5 + 0,3 palabras de entrada + 2,4 palabras de referencia; verificación = 3 + 0,3 palabras de entrada y salida. Corrección como fracción de creación: A 0; K 0,5; B 0,25; C 0,6; D/F 1 (reescritura). Asistido = inferencia observada (wall_seconds) + verificación + corrección. Ahorro agregado = 100 × (1 − suma asistido / suma creación). No fueron cronometrados humanos. Ahorro sin inferencia representa un límite superior de este supuesto, incluso con latencia cero. No incluye otras interacciones ni coste de descarga, y detección de errores presupone revisión correcta. Los resultados dependen de los coeficientes elegidos: no son evidencia empírica de productividad. La copia se penaliza por tiempo de corrección, no por fidelidad semántica.

## Resultados

| Tarea | Ejecuciones | A | K | B | C | D | F | Puntaje medio | Ahorro estimado |
|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| Resumen | 1728 | 98 | 612 | 251 | 225 | 374 | 168 | 66,66 | −4,06% |
| ES→EN | 864 | 313 | 0 | 215 | 24 | 210 | 102 | 65,12 | 25,45% |
| EN→ES | 864 | 132 | 0 | 166 | 33 | 371 | 162 | 44,64 | −2,11% |
| Total | 3456 | 543 | 612 | 632 | 282 | 955 | 432 | 60,77 | 4,31% |

La diferencia observada por dirección no identifica un efecto causal del idioma: los grupos contienen textos diferentes, no pares invertidos. El promedio general mezcla modelos y tareas que no se usarían indistintamente en producción.

| Tarea | Configuración candidata | Puntaje | D/F | t/s mediana | Creación media (s) | Corrección media (s) | Asistido medio (s) | Ahorro |
|---|---|---:|---:|---:|---:|---:|---:|---:|
| Resumen | Qwen3 600M Q4 | 78,44 | 15/96 | 32,60 | 45,90 | 22,86 | 39,94 | 12,99% |
| Resumen | LFM2.5 350M Q4 | 69,95 | 25/96 | 51,07 | 45,90 | 24,14 | 40,36 | 12,07% |
| ES→EN | Qwen3.5 800M Q8 | 86,67 | 6/48 | 16,49 | 49,40 | 7,35 | 22,40 | 54,67% |
| ES→EN | Qwen2.5 500M Q4 | 86,25 | 6/48 | 23,68 | 49,40 | 10,74 | 25,03 | 49,33% |
| ES→EN | Qwen2 500M Q4 | 85,31 | 7/48 | 30,35 | 49,40 | 11,77 | 25,86 | 47,65% |
| EN→ES | Qwen3.5 800M Q8 | 75,42 | 12/48 | 16,72 | 42,88 | 14,91 | 28,05 | 34,57% |
| EN→ES | LFM2.5 350M Q8 | 71,67 | 14/48 | 32,27 | 42,88 | 16,43 | 28,84 | 32,72% |

Qwen3.5 800M Q8 lidera traducción agregada (81,04; 18/96 D/F; ahorro 45,33%) y promedio global con igual peso por caso (75,16; 46/192 D/F; ahorro 25,50%). No se ha probado su versión Q4 en esta fuente.

SmolLM2 360M Q8 obtiene 77,97 en resumen, pero 62 K y cero A; ahorro −1,78%. LFM2.5 350M Q4 obtiene 23 A (máximo en resumen), frente a 14 de Qwen3 Q4. Qwen3 Q4 tiene seis casos con algún D/F en resumen, LFM2.5 Q4 nueve. La elección no debe reducirse al puntaje.

T15 y T32 fallan las 54 ejecuciones de cada caso: media cucharadita se convierte en cucharadita, pizca u otra cantidad; el préstamo de un cuaderno se transforma en levantar, leer, entregar o cambiar la propiedad. T23, ejemplo de inversión lógica: Qwen3.5 Q8 traduce la excepción de reembolso como condición positiva; LFM Q4 preserva la excepción en sus tres ejecuciones (una A y dos B). Velocidad y fluidez no garantizan fidelidad.

## Decisión provisional y próximos pasos

Promover a validación de navegador/móvil (no producción sin revisión):
1. Qwen3 600M Q4 y LFM2.5 350M Q4, resumen.
2. Qwen2.5 500M Q4 y Qwen2 500M Q4, ES→EN.
3. LFM2.5 350M Q8, EN→ES.
4. Qwen3.5 800M Q8, referencia de calidad de traducción en ambas direcciones, y evaluar Q4 si se consigue.
5. Qwen2 500M Q8, contraste opcional para resumen.

Mantener Q4 y Q8 donde la evidencia lo justifique, no elegir exclusivamente por precisión ni generación. En resumen Qwen3 Q4 supera FP16 y Q8 con este corpus; no implica superioridad general de Q4. No recomendar SmolLM2 para traducción ES/EN en las condiciones observadas.

Siguiente etapa: mediciones en dispositivos reales (gama baja, media, alta; equipos antiguos), tiempo de carga e inferencia, memoria pico, tamaño, estabilidad, rendimiento térmico y energía; preservar semántica por runtime. Hacer evaluación humana cronometrada y ciega (aleatorizar orden y condiciones desde cero/asistida), separar casos y repeticiones, usar corpus nuevo con contrapartes de traducción invertidas, y revisar sensibilidad a escalas, tiempos, cuantización, prompts y fallos sistemáticos. Evaluar modelos especializados pequeños no incluidos en Ollama y corpus independiente de interferencia asociativa en otra fase.

No se considera ningún modelo apto para aceptación automática. La revisión y posibilidad de edición son parte de la propuesta de Vitae.

## Artefactos

Evaluación individual consolidada en CSV y JSONL: incluye entrada, referencia, respuesta, clasificación, explicación semántica, estimaciones de corrección/creación/verificación y datos observados de inferencia. Ranking consolidado: cinco ámbitos (resumen, ES→EN, EN→ES, traducción total, total) y 18 filas por ámbito. Ranking por caso: 64 filas, 54 ejecuciones por caso. Los campos cases_any_DF y cases_all_AB/AKB agrupan por caso dentro del subconjunto; no representan inferencias independientes. Los bloques individuales se conservan como trazabilidad.

### Archivos del experimento

- Corpus: [v1.json](../../corpus/v1.json).
- `evaluations-01.jsonl.gz` a `evaluations-06.jsonl.gz`: seis partes gzip independientes, contienen sin pérdida las 3.456 evaluaciones individuales consolidadas; se pueden leer con Python estándar.
- `ranking.csv` y `ranking-by-case.csv`: tablas agregadas publicadas.
- `run-manifest.json`: metadatos de configuración, hashes de origen/modelos, plantillas y entorno, extraídos de las inferencias originales.
- `analyze.py`: reconstruye el CSV individual y ambos rankings a partir de las seis partes.

Ejecutar desde cualquier directorio: `python analyze.py --out ./derived` (sin dependencias externas). El JSONL consolidado y CSV pueden reconstruirse localmente. El volcado original de Ollama se conserva en `results.jsonl` (3.456 líneas según el diff de incorporación). Su SHA-256 remoto queda pendiente de comprobación independiente.

- `results.jsonl`: resultados originales de inferencia, incluidos los metadatos de las llamadas.
- `vitae_ollama.py`: script de ejecución aportado junto con los resultados.
- `models_ollama.json`: configuración de modelos aportada junto con el script.
