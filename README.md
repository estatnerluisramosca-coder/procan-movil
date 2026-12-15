# PROCAN Móvil

Aplicación Android de inventario y registro de ventas para comerciantes de La Cancha, Cochabamba, Bolivia.

## Propósito

PROCAN ayuda a pequeños puestos a anotar existencias y ventas desde un teléfono. La interfaz se prepara según el tipo de comercio elegido al iniciar. Los registros se guardan localmente con SQLite.

**Usuarios objetivo:** comerciantes de mercados y ferias que prefieren controles claros y flujos cortos en el celular.

## Estado

Prototipo móvil, versión **0.2.0**. La compilación Android de GitHub Actions pasó en el [run #10](https://github.com/estatnerluisramosca-coder/procan-movil/actions/runs/49549716091). En un teléfono físico se reportó que la app se cierra durante el arranque; la causa todavía no está identificada y los flujos de aceptación siguen pendientes.

## Funciones implementadas en el código

- Cuestionario inicial para verduras, frutas, ropa, electrodomésticos u otro comercio.
- Inventario vacío al inicio; cada comerciante registra sus propios productos.
- Verduras y frutas: producto con medida, precio y existencias; ventas con cantidades fraccionarias.
- Ropa y electrodomésticos: inventario de artículos enteros; la medida y el precio se eligen al vender.
- Historial de ventas y resumen en Inicio.
- Persistencia local SQLite al confirmar productos, perfil y ventas. No hay cuenta, servidor ni sincronización entre teléfonos.

Las medidas y reglas de descuento están descritas en [requisitos](docs/requisitos.md) y [modelo de datos](docs/modelo-de-datos.md).

## Tecnologías y requisitos

- C# y .NET MAUI 10.
- Android 6.0 o posterior como plataforma mínima (API 23).
- Destino de compilación: Android 16 / API 36.
- SQLite local mediante sqlite-net-pcl.
- Compilación local: SDK de .NET 10, carga MAUI para Android y Android SDK API 36. La guía está en [instalación](docs/manuales/instalacion.md).

## Ejecutar y obtener el APK

Para abrir el proyecto en Visual Studio, abre PROCAN.Movil.sln. Para compilar localmente en Windows, ejecuta scripts/build-apk-debug.cmd.

También se puede iniciar una compilación en GitHub Actions desde [Actions](https://github.com/estatnerluisramosca-coder/procan-movil/actions) → **Build Android APK** → **Run workflow**. Al terminar correctamente, abre la ejecución y descarga el artefacto **PROCAN-Android-Debug-apk**. El artefacto se conserva hasta 90 días. El APK de depuración sirve para instalar y probar; para distribuir una versión Release se debe configurar una firma de publicación sin subir claves al repositorio.

El APK se entrega como artefacto de GitHub Actions, separado del código fuente.

## Vista previa en Windows

El código de la vista previa de escritorio está en [src/PROCAN.Visor](src/PROCAN.Visor/README.md). Es un proyecto independiente de Windows Forms para revisar la interfaz desde Visual Studio en Windows, sin emulador Android. Abre `src/PROCAN.Visor/PROCAN.Visor.sln` y ejecuta con **F5**. Esta vista previa usa datos temporales en memoria: no es la app móvil y no comparte sus datos SQLite.

## Documentación

- [Visión y alcance](docs/vision-y-alcance.md)
- [Requisitos verificables](docs/requisitos.md)
- [Arquitectura](docs/arquitectura.md)
- [Modelo de datos](docs/modelo-de-datos.md)
- [Planificación](docs/planificacion/planificacion.md), [Gantt](docs/planificacion/gantt.md) y [seguimiento](docs/planificacion/seguimiento.md)
- [Diagramas](docs/diagramas/)
- Manuales: [instalación](docs/manuales/instalacion.md) y [uso](docs/manuales/usuario.md)
- [Integrantes y roles](docs/equipo/integrantes-y-roles.md) y [acuerdos de trabajo](docs/equipo/acuerdos-de-trabajo.md)

## Equipo

Los nombres, roles académicos y acuerdos del equipo están pendientes de confirmación. No se atribuye autoría a una cuenta de GitHub en ausencia de esa información.

## Datos locales

La base procan_local.db3 vive en el almacenamiento privado de la aplicación. Android la elimina al desinstalar la app o borrar sus datos. No se incluye una base de datos de usuarios ni datos reales en Git; el esquema nace de los modelos C#.
