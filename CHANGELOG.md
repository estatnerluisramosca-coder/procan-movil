# Registro de cambios

Los cambios se registran por versión y en orden cronológico inverso.

## [Sin publicar] - 2026-12-15

- Se añadieron pruebas unitarias para los factores de venta, giro y cantidades fraccionarias.
- GitHub Actions compila también la vista previa WinForms y ejecuta las pruebas unitarias.
- Se amplió el manual de usuario y se agregaron la guía técnica, el informe QA, la guía de defensa, la plantilla de aportes y la lista de publicación.
- La aceptación Android sigue pendiente por el cierre al iniciar reportado en el HONOR X6b; no se publicó `v1.0.0`.

## [0.2.0] - 2026-12-14

- Corrección de compatibilidad con .NET MAUI 10 en teclados numéricos y filtros de fecha.
- Actualización de sqlite-net-pcl para retirar la versión antigua de SQLite que generaba una alerta de seguridad.
- Verificación de compilación del APK de depuración en GitHub Actions; queda pendiente probarlo en un teléfono Android.
- Organización del código móvil existente bajo src/PROCAN.Movil/.
- Documentación de alcance, requisitos, arquitectura, datos, planificación y uso.
- Preparación del flujo de GitHub Actions para generar un APK de depuración.

## [0.1.0] - Sin fecha documentada

- Prototipo móvil con cuestionario de tipo de comercio, inventario, ventas, historial y SQLite local.
- La fecha y el detalle de esta versión deben verificarse con el historial original del equipo.
