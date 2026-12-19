---
artifact:
  kind: document
  type: behavior
  target: Asistencia e intercambio de conocimiento personal
metadata:
  tags: [asistencia, autonomia, interoperabilidad, conocimiento-personal]
  relates:
    - target: trajectory-behavior.md
      relation: facilita
      reason: Los modos de asistencia permiten realizar la recuperación, especialización, generalización y reconciliación descritas en el comportamiento de trayectorias.
    - target: trajectory-consistency.md
      relation: sujeto-a
      reason: Las propuestas asistidas de modificación deben respetar la confirmación humana y las condiciones de integridad de las trayectorias.
---
# Asistencia e interoperabilidad

## ¿Qué debe ocurrir?

### Responsabilidad de la asistencia

Vitae facilita que la persona reconozca, exprese, organice y transforme su conocimiento. No decide unilateralmente su significado, valor o veracidad. Distingue las operaciones deterministas de las interpretaciones que requieren juicio humano o asistencia no determinista.

### Modos de asistencia

| Modo | Interacción |
| --- | --- |
| Autónomo | La persona aporta y edita conocimiento directamente, sin IA. |
| Intercambio manual | Vitae prepara texto de contexto mediante una plantilla determinista, una intención seleccionada y texto libre de la persona. Esta decide qué compartir con un proveedor y puede reincorporar su respuesta. |
| Proveedor mediante API | La persona autoriza la solicitud al proveedor y puede revisar e incorporar la respuesta. |
| Modelo local | La persona autoriza la solicitud al modelo local y puede revisar e incorporar la respuesta. |

Los cuatro modos pertenecen a la orientación del producto. La realización inicial prioriza el modo autónomo y el intercambio manual; no se afirma que las integraciones API o locales estén implementadas.

El modo puede tener una preferencia predeterminada y particularizarse por interacción (conocimiento parcialmente aceptado). Cambiarlo no pierde información ya introducida, no autoriza por sí mismo compartirla y no impide completar la interacción sin proveedor.

### Contexto y alcance

La asistencia puede abordar un campo, una unidad de conocimiento o un conjunto transversal de unidades. Estos niveles son orientaciones parcialmente aceptadas, no una estructura de datos obligatoria. El contexto preparado responde a la necesidad concreta y permanece bajo control de la persona.

Los mismos modos se reutilizan para recuperar conocimiento de documentos existentes, especializar, generalizar y reconciliar trayectorias. No se exige un mecanismo de IA distinto por operación ni se elimina la edición manual.

### Reincorporación de conocimiento

Vitae facilita reincorporar resultados mediante propuestas revisables. La persona puede aceptar, editar o descartar las modificaciones propuestas; ninguna respuesta externa constituye por sí misma conocimiento consolidado. Las propuestas deterministas pueden presentarse preseleccionadas, mientras las no deterministas comienzan excluidas, conforme a las reglas de coherencia.

La propuesta puede originarse fuera de Vitae. La interoperabilidad debe facilitar que una asistencia externa comprenda el significado del dominio, intercambie información en formatos reconocibles y respete la autoridad humana. La posibilidad de una Skill pública para explicar estos formatos es una orientación parcialmente aceptada, no un artefacto existente.

La validación estructural de una respuesta no demuestra su veracidad ni suficiencia semántica. Vitae facilita la comprobación de las interpretaciones; la persona conserva la decisión material.

### Privacidad contextual

La persona decide qué información entrega a sistemas externos. Seleccionar un modo de asistencia no equivale a autorizar una transferencia. La preparación o síntesis local mediante un modelo pequeño es una hipótesis experimental y no una garantía de anonimización ni de privacidad frente a terceros.

## Cuestiones abiertas

No se determinan todavía el contrato de intercambio, las plantillas concretas, el esquema de propuestas, los proveedores, los modelos locales ni la granularidad de autorización. Deben evaluarse la calidad y el coste de la asistencia local. La autonomía sin proveedor permanece como condición del producto.

## Procedencia

Semantic Pressure de Vitae, revisión 21: A2, A3, A4, A5 y A9p ratificadas; A6, A7, A8, A10, A14 y A54 parcialmente aceptadas; consolidaciones aprobadas C1, C2, C3 y C7. Las reglas de confirmación y consolidación se complementan con C11. La fuente exploratoria permanece fuera del repositorio público.
