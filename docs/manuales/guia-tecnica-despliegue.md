# Guía técnica y de despliegue

## Componentes del repositorio

- `src/PROCAN.Movil/`: aplicación Android con C# y .NET MAUI 10.
- `src/PROCAN.Visor/`: visor de escritorio con Windows Forms y .NET Framework 4.8. No es la app móvil ni usa su base SQLite.
- `tests/PROCAN.Movil.Tests/`: pruebas unitarias de reglas de negocio puras.
- `.github/workflows/build-android-apk.yml`: pruebas, compilación Android y compilación del visor Windows en GitHub Actions.

## Diseño y responsabilidades

La arquitectura está en [arquitectura.md](../arquitectura.md). Las clases principales son:

| Clase | Responsabilidad |
| --- | --- |
| `App` | Lee el tipo de comercio guardado y elige cuestionario o navegación principal. Da acceso a la instancia compartida de `LocalDatabase`. |
| `AppShell` | Presenta navegación entre Inicio, Productos, Vender e Historial. |
| `OnboardingPage` | Registra el tipo de comercio elegido. |
| `HomePage` | Muestra resumen y actividad reciente. |
| `ProductsPage` y `ProductFormPage` | Buscan, crean y editan productos con validaciones según el comercio. |
| `SalePage` | Calcula total, valida la venta y solicita confirmación antes del registro. |
| `HistoryPage` | Consulta ventas guardadas. |
| `LocalDatabase` | Crea/migra tablas y ejecuta lecturas/escrituras SQLite; registra venta y descuento de existencias en una transacción. |
| `Product`, `Sale`, `BusinessProfile` | Modelos de persistencia; importes en centavos y cantidades en milésimas. |
| `BusinessRules` | Decide las medidas disponibles, admite fracciones en verduras/frutas y calcula el factor de unidades por medida. |

### Registro y descuento de una venta

1. `SalePage.ConfirmSale` valida producto, cantidad, unidad, precio y existencias y muestra el total.
2. Tras confirmar, llama a `LocalDatabase.RegisterSaleAsync`.
3. El servicio vuelve a validar los datos dentro de una transacción SQLite, inserta `Sale` y descuenta `Product.StockMilli`.
4. Si la validación o escritura falla, la transacción no debe dejar una venta guardada con existencias sin actualizar.

Para ropa, `BusinessRules.StockFactor` define Unidad 1, Par 2, Cuarta 3, Media docena 6 y Docena 12. Las reglas se prueban en el proyecto MSTest.

## Base de datos

La app usa SQLite local; no usa SQL Server ni un servidor remoto. El servicio crea `procan_local.db3` bajo `FileSystem.AppDataDirectory`. Modelos y tablas actuales:

- `merchant_profile_v2` desde `BusinessProfile`.
- `products_v2` desde `Product`.
- `sales_v2` desde `Sale`.

El modelo y el esquema se describen en [modelo-de-datos.md](../modelo-de-datos.md). No se versiona un archivo de base prellenado: el esquema se crea desde los modelos C#. Los registros no están cifrados adicionalmente ni se sincronizan; Android los elimina al borrar datos o desinstalar.

## Preparar y ejecutar en desarrollo

Para compilar Android localmente se requiere Windows, Visual Studio con .NET MAUI para Android o .NET 10 con el workload `maui-android`, Android SDK API 36 y JDK 17. NuGet debe estar accesible para restaurar dependencias. Las instrucciones para generar el APK de depuración están en [instalacion.md](instalacion.md).

Las pruebas de reglas se ejecutan con:

```powershell
dotnet test tests/PROCAN.Movil.Tests/PROCAN.Movil.Tests.csproj --configuration Release
```

Para revisar el visor de Windows, abre `src/PROCAN.Visor/PROCAN.Visor.sln` en Visual Studio y ejecuta con F5. Requiere Windows y el targeting pack de .NET Framework 4.8. Solo compila y representa la interfaz; guarda los datos en memoria y se reinicia al cerrar.

## Integración continua

Al enviar cambios a `main` o ejecutar manualmente el workflow `Build Android APK`, GitHub Actions corre pruebas unitarias, prepara Java 17 y .NET 10, instala MAUI Android, publica un APK Debug como artefacto con retención de 90 días y compila el visor de Windows en un runner Windows. Un resultado verde acredita compilación y pruebas automatizadas listadas; **no acredita la instalación, arranque ni aceptación funcional en un teléfono físico**.

## Despliegue y publicación

El artefacto APK Debug de Actions es para evaluación y pruebas. Para distribuir Release se debe generar y proteger una clave de firma fuera del repositorio, definir el procedimiento de recuperación del almacén local, probar en dispositivos y completar el informe de aceptación. No hay servidor ni infraestructura en la nube que desplegar.

No publicar la etiqueta `v1.0.0` hasta cerrar los bloqueos de [la lista de entrega](../release-checklist.md), en especial el cierre al arrancar reportado en Android. Para diagnosticarlo, adjuntar el error completo de Android Runtime (`adb logcat` filtrado por `AndroidRuntime`/`MonoDroid`) y el modelo/versión de Android, ocultando datos personales.

## Limitaciones actuales

- El usuario reportó que la aplicación móvil se cierra al abrir en un HONOR X6b; no hay registro técnico para identificar la causa.
- No se completó aún una aceptación del APK en un teléfono.
- Los screenshots del manual son referencias de la vista previa Windows, no una evidencia Android.
- No hay sincronización, cuentas, copia en nube, cifrado de base adicional ni publicación firmada Release.
