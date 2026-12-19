---
artifact:
  kind: document
  type: behavior
  target: Formación y evolución de trayectorias
metadata:
  tags: [trayectorias, intenciones, integridad]
  relates:
    - target: trajectory-consistency.md
      relation: sujeto-a
      reason: La especialización, generalización y consolidación descritas aquí deben preservar la ascendencia suficiente, la ramificación estricta y la integridad del estado consolidado.
---
# Formación y evolución de trayectorias

## ¿Qué debe ocurrir?

### Comenzar desde una necesidad

La persona puede comenzar expresando conocimiento sobre sí misma o preparando una presentación para una intención concreta, por ejemplo una candidatura. En ambos casos se forma conocimiento de trayectoria personal. No se exige completar previamente un perfil general. Vitae explicita la existencia de esa trayectoria y facilita su construcción progresiva, incluso recuperando información de currículums preexistentes, mediante los modos de asistencia disponibles.

### Especializar

Cuando la persona desea mostrarse de una manera más específica, Vitae facilita expresar la intención y transformar el conocimiento de un antecedente suficiente. La persona puede seleccionar, omitir, reorganizar, reformular y sintetizar ese conocimiento. La trayectoria resultante conserva dependencia semántica respecto de su antecedente.

Si la intención requiere conocimiento independiente ausente del antecedente, se facilita enriquecer la ascendencia pertinente o derivar desde un antecedente suficiente más cercano. No se incorpora silenciosamente conocimiento a otras trayectorias.

### Generalizar

Cuando la persona desea integrar trayectorias, Vitae facilita construir una trayectoria generalizadora que sustente a las integradas y reorganizar la ramificación. La asistencia no determinista puede reducir el esfuerzo de formular esa generalización; la persona también puede construirla mediante bloques editables manualmente.

Si desea una expresión selectiva de lo integrado, puede especializar la trayectoria generalizada. La generalización no equivale a crear una hija con varios padres.

### Preparar y reconciliar cambios

La persona puede editar conocimiento de cualquier trayectoria. Ante una modificación se evalúa recursivamente la ascendencia hasta la trayectoria personal y la coherencia de las descendientes pertinentes. La evaluación ascendente comprueba si los antecedentes sustentan la modificación; la descendente comprueba si las derivaciones siguen siendo suficientes y adecuadas a sus propias intenciones.

Vitae facilita propuestas de reconciliación, sin exigir que cada trayectoria incorpore toda modificación. Las propuestas deterministas se presentan preseleccionadas y las no deterministas inicialmente excluidas; cada modificación permanece sujeta a decisión humana.

La preparación admite inconsistencias temporales. Rechazar una propuesta no obliga a abandonar toda la edición, pero una modificación dependiente cuya integridad no se resuelve no puede consolidarse como válida.

### Confirmar y consolidar

La persona confirma las modificaciones que desea conservar. Antes de consolidarlas se verifica la integridad determinísticamente comprobable y se facilita la evaluación interpretativa de suficiencia y adecuación a la intención.

Los cambios semánticamente dependientes se consolidan conjuntamente. Los independientes pueden confirmarse por separado. Solo las trayectorias que requieren modificaciones confirmadas cambian materialmente; evaluar una trayectoria no equivale a modificarla.

Ejemplo ilustrativo: si una persona incorpora experiencia docente a una trayectoria especializada en investigación, se examina si sus antecedentes sustentan esa experiencia. Si no, se propone enriquecer la ascendencia pertinente o reubicar la derivación. Una trayectoria hermana orientada a otro propósito no tiene que incorporar esa experiencia solo por compartir un antecedente.

## Límites y cuestiones abiertas

No se fija una secuencia de pantallas, un algoritmo de reconciliación ni una implementación de atomicidad. La identificación automática de dependencias semánticas y la calidad de las propuestas asistidas requieren realización y evaluación posteriores. El historial y la recuperación de modificaciones se describen en [Conservación e integridad histórica](knowledge-conservation.md).

## Procedencia

Semantic Pressure de Vitae, revisión 21: P14, P42–P51; consolidaciones C7, C9 y C11. P13 conserva la posición histórica de no exigir una trayectoria previamente elaborada; C9 precisa que comenzar creando un currículum genera también la trayectoria personal si aún no existe. La fuente exploratoria no se publica en esta rama.
