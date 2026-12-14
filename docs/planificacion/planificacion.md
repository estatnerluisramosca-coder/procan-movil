# Planificación del proyecto

## Estado y alcance del plan

No se recibió el cronograma oficial del semestre, sus fechas límite ni la asignación de responsables. Este plan es una propuesta de cierre técnico; el equipo debe reemplazar las estimaciones con su planificación aprobada.

## Hitos

| Hito | Entregable | Dependencias | Responsable |
| --- | --- | --- | --- |
| H1. Repositorio documentado | Estructura, README, documentos y políticas iniciales | Código fuente disponible | Pendiente de asignar |
| H2. Compilación reproducible | Workflow Android de GitHub Actions y artefacto APK Debug | H1; repo y Actions habilitados | Pendiente de asignar |
| H3. Aceptación funcional | Evidencia en un teléfono Android para onboarding, inventario, ventas e historial | H2 | Pendiente de asignar |
| H4. Cierre de entrega | Documentación y limitaciones revisadas; firma Release decidida | H3; decisión de licencia y firma | Pendiente de asignar |

## Dependencias y riesgos

- El primer build necesita restaurar paquetes NuGet y descargar dependencias Android.
- La app local almacena datos dentro del teléfono; no ofrece recuperación si se desinstala o se borran sus datos.
- Falta confirmar los integrantes, responsables, fechas y licencia.
- El APK de depuración no equivale a un paquete de publicación firmado.

El Gantt de referencia está en gantt.md; el seguimiento está en seguimiento.md.
