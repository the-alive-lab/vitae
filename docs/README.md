# Documentación de Vitae

Esta superficie organiza el conocimiento vigente mediante VSlices Docs Standard. La navegación semántica se realiza mediante Continuity Paths, no mediante jerarquías físicas por dominio, versión o tema.

## Organización física

```text
docs/
├── README.md
├── sources/
│   └── initial-definition.json
├── documents/
├── nexus/
├── domain-context.json
├── domain-context.md
├── software-initiative.json
└── software-initiative.md
```

El árbol representa la estructura objetivo; los nombres de Paths son ilustrativos. Los artefactos se incorporan conforme se materializan.

| Ubicación | Responsabilidad |
| --- | --- |
| Raíz de `docs/` | Continuity Paths como puntos de entrada al conocimiento y este README de orientación. |
| `documents/` | Documents autocontenidos y reutilizables. |
| `nexus/` | Composiciones de perspectivas relacionadas, cuando sean pertinentes. |
| [sources/](sources/) | Evidencia original con procedencia y revisión. |

No se introduce una carpeta `paths/` ni una envoltura `knowledge/`. Las ramificaciones se expresan mediante Paths y referencias. Otras carpetas requieren una responsabilidad distinta que las justifique.

## Autoría y procedencia

- La [definición inicial](sources/initial-definition.json) es fuente primaria de la reconstrucción del dominio. Las revisiones y decisiones posteriores verificables permiten establecer la posición vigente.
- Los Documents explican conocimiento autocontenido y citan fragmentos exactos de sus fuentes.
- JSON es la persistencia canónica experimental de Docs Standard preview.2; Markdown es una proyección. Conservar identidades, relaciones y procedencia.
- Las páginas públicas y declaraciones del producto viven en la aplicación y pueden referenciar los artefactos que las sustentan. El mecanismo concreto de referencia queda abierto.
- El código y la investigación aportan evidencia de realización, no autoridad automática sobre el significado del dominio.

## Continuidades iniciales

- `domain-context`: conocimiento del dominio independiente de la versión del producto.
- `software-initiative`: definición funcional del MVP, reutilizando conocimiento del dominio.

Ambas están pendientes de materialización. Se enlazarán aquí cuando existan.

## Transición

La carpeta [domain/](domain/) se conserva temporalmente como referencia de organización e interpretación anterior, no como fuente primaria. Se retirará tras verificar la reconstrucción, preservando su historia en Git. Las fuentes originales permanecerán intactas.

[Volver al repositorio](../README.md).
