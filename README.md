# PROCAN Móvil

Aplicación Android de inventario y registro de ventas para comerciantes de La Cancha, Cochabamba, Bolivia.

## Propósito

PROCAN ayuda a pequeños puestos a anotar existencias y ventas desde un teléfono. La interfaz se prepara según el tipo de comercio elegido al iniciar. Los registros se guardan localmente con SQLite.

**Usuarios objetivo:** comerciantes de mercados y ferias que prefieren controles claros y flujos cortos en el celular.

## Estado

Prototipo móvil, versión **0.2.0**. La compilación Android pasó en GitHub Actions, pero en un teléfono físico se reportó que la app se cierra durante el arranque. La causa sigue sin identificarse y los flujos de aceptación del teléfono continúan pendientes. Las pruebas unitarias de reglas y la compilación del visor de Windows se ejecutan en GitHub Actions.

## Funciones implementadas en el código

- Cuestionario inicial para verduras, frutas, ropa, electrodomésticos u otro comercio.
- Inventario vacío al inicio; cada comerciante registra sus propios productos.
- Verduras y frutas: producto con medida, precio y existencias; ventas con cantidades fraccionarias.
- Ropa y electrodomésticos: inventario de artículos enteros; la medida y el precio se eligen al vender.
- Historial de ventas y resumen en Inicio.
- Persistencia local SQLite al confirmar productos, perfil y ventas, implementada en el código; la permanencia de datos debe confirmarse con una prueba funcional en Android. No hay cuenta, servidor ni sincronización entre teléfonos.

Las medidas y reglas de descuento están descritas en [requisitos](docs/requisitos.md) y [modelo de datos](docs/modelo-de-datos.md).

La lógica de las medidas tiene pruebas unitarias en [tests](tests/PROCAN.Movil.Tests/); su último resultado debe consultarse en GitHub Actions. Las pruebas no equivalen a una aceptación de la app en un teléfono.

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
- Manuales: [instalación](docs/manuales/instalacion.md), [uso](docs/manuales/usuario.md) y [guía técnica y de despliegue](docs/manuales/guia-tecnica-despliegue.md)
- [Guía técnica y de despliegue](docs/manuales/guia-tecnica-despliegue.md)
- [Informe QA y aceptación](docs/qa/informe-qa-aceptacion.md)
- [Presentación para defensa (PPTX)](docs/presentacion/PROCAN-defensa.pptx) y [guion](docs/presentacion/defensa-tecnica.md)
- [Aportes individuales](docs/equipo/aportes-individuales.md)
- [Lista de cierre y publicación v1.0.0](docs/release-checklist.md)
- [Integrantes y roles](docs/equipo/integrantes-y-roles.md) y [acuerdos de trabajo](docs/equipo/acuerdos-de-trabajo.md)

## Entrega del Hito 5

- La versión `v1.0.0` no está publicada: primero deben aprobarse las pruebas funcionales en Android y resolverse el cierre al iniciar.
- El video comercial de 3–5 minutos queda pendiente de incorporación por el integrante que lo realizará. El guion de defensa técnica sí está en la documentación.
- Los nombres del equipo, responsables y aportes individuales deben completarse con información verificada por el propio equipo.

## Equipo

Los nombres, roles académicos y acuerdos del equipo están pendientes de confirmación. No se atribuye autoría a una cuenta de GitHub en ausencia de esa información.

## Datos locales

La base procan_local.db3 vive en el almacenamiento privado de la aplicación. Android la elimina al desinstalar la app o borrar sus datos. No se incluye una base de datos de usuarios ni datos reales en Git; el esquema nace de los modelos C#.
