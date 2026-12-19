---
artifact:
  kind: document
  type: consistency
  target: Ramificación semántica de trayectorias en Vitae
metadata:
  tags: [trayectorias, intenciones, integridad]
  relates:
    - target: vocabulary.md
      relation: depende-de
      reason: Las reglas de ascendencia y suficiencia presuponen los significados de trayectoria, intención, proyección y generalización definidos en el vocabulario.
---
# Coherencia de las trayectorias

## ¿Qué debe mantenerse coherente?

### Unidad de significado

Cada trayectoria expresa conocimiento orientado por una intención. La trayectoria personal constituye la raíz del conocimiento voluntariamente aportado. Comenzar creando un currículum genera también la trayectoria personal si aún no existe, y esto debe explicitarse, sin exigir que la persona complete previamente una biografía ni mostrarle una interfaz ajena a su necesidad.

### Ramificación estricta

Cada trayectoria derivada tiene un único antecedente directo. La ramificación no admite ciclos ni múltiples padres. La ascendencia expresa dependencia semántica, no precedencia cronológica de creación.

Una derivación transforma conocimiento: puede seleccionar, omitir, reorganizar, reformular o sintetizar. Una formulación nueva sustentada por conocimiento antecedente no equivale necesariamente a introducir un hecho independiente.

Si una hija necesita conocimiento independiente que su padre no contiene, debe incorporarse ese conocimiento a la ascendencia pertinente, preservando las intenciones de cada trayectoria, o situarse la derivación bajo otro antecedente suficiente. No se consolida una hija semánticamente emancipada de su padre.

### Mínima ascendencia suficiente

La derivación debe partir del antecedente suficiente más cercano, no necesariamente de la raíz. Por ejemplo, si una trayectoria de ingeniería deriva de una profesional que también contiene investigación, una intención que combine ingeniería e investigación puede requerir derivar desde la profesional en vez de desde ingeniería.

La suficiencia es semántica, no una comparación literal de textos ni una operación aritmética. La persona conserva autoridad sobre su evaluación.

### Generalización

Integrar trayectorias mediante generalización implica construir un antecedente que sustente las trayectorias integradas. Si se desea una combinación selectiva, primero se generaliza y luego se especializa. No se introduce una relación de múltiples padres.

Ejemplo ilustrativo: una trayectoria profesional y una artística pueden quedar bajo una nueva trayectoria generalizadora, siempre que esta conserve conocimiento suficiente para ambas y mantenga su propia relación válida con la ascendencia existente. Su creación posterior no impide que sea su antecedente semántico.

### Evolución y consolidación

Ante cambios se evalúa la coherencia recursivamente hacia los antecedentes y descendientes pertinentes. Evaluar no implica modificar todos los nodos ni incorporar automáticamente cada dato nuevo a todas las hijas.

Las modificaciones dependientes se consolidan conjuntamente; conjuntos independientes pueden confirmarse por separado. Se exige confirmación humana y verificación de integridad antes de consolidar. Las propuestas deterministas se presentan preseleccionadas y las no deterministas inicialmente excluidas, conservando la decisión individual.

La edición en preparación puede contener inconsistencias temporales; estas no deben convertirse en estados consolidados inválidos.

### Responsabilidad de verificación

Vitae garantiza las condiciones determinísticamente verificables de estructura e historial. Facilita la evaluación de suficiencia semántica y adecuación a la intención, sin atribuirse capacidad de decidirlas infaliblemente. La asistencia de IA puede reducir el coste de generalizar y reconciliar; la edición y evaluación manual permanecen disponibles.

## Límites

No se determina un algoritmo de suficiencia, una estructura de persistencia ni un protocolo transaccional. Tampoco se exige una actualización material de todos los antecedentes ante cualquier cambio.

## Procedencia

Semantic Pressure de Vitae, revisión 21: P42–P51 (A42–A51, no ratificadas individualmente como suficientes); consolidaciones C9 y C11. Las formulaciones de independencia de copias de P12 y derivación opcional de P39 pertenecen a una posición anterior y no autorizan independencia semántica en la ramificación vigente. La fuente exploratoria permanece fuera del repositorio público.
