# Informe QA y aceptación

**Versión evaluada:** fuente del repositorio posterior al prototipo 0.2.0
**Fecha de actualización:** 15/12/2026
**Estado global:** no aceptado para uso final; existe un bloqueo conocido en Android.

## Alcance y evidencia disponible

| Verificación | Resultado disponible | Interpretación |
| --- | --- | --- |
| Compilación Android en GitHub Actions | Run #13 terminó correctamente antes de incorporar este conjunto de pruebas. [Ver ejecución](https://github.com/estatnerluisramosca-coder/procan-movil/actions/runs/49558665612). | Confirma que aquella revisión de la fuente compiló; no valida el teléfono ni estos cambios posteriores. |
| Pruebas unitarias de reglas | Incorporadas en `tests/PROCAN.Movil.Tests/`; su ejecución en Actions queda pendiente al integrar estos cambios. | Cubren factores y medidas; no cubren pantallas, SQLite ni Android. |
| Compilación visor Windows | Se agregará a Actions con estos cambios; pendiente de ver resultado. | Confirma compilación; no equivale a aceptar el APK. |
| Capturas Windows | Tres capturas de referencia en `docs/manuales/imagenes/`. | Muestran el cuestionario, Inicio e inventario del visor; no son capturas móviles ni demuestran persistencia. |
| Ejecución en HONOR X6b | El usuario informa que el APK muestra el logo y luego se cierra. No hay logcat adjunto. | Bloqueo abierto; causa desconocida, no se puede marcar como corregido. |

## Pruebas automatizadas incorporadas

Las pruebas MSTest de `BusinessRules` comprueban que Par, Cuarta, Media docena y Docena descuenten 2, 3, 6 y 12; que Unidad y medidas no transformadas descuenten 1; que verduras y frutas no usen factores de ropa; y que las unidades disponibles correspondan al giro. Son pruebas de lógica aislada, no del registro transaccional en SQLite.

Registrar aquí el resultado real de GitHub Actions para el commit que incorpora estas pruebas:

| Commit / workflow | Resultado | Enlace |
| --- | --- | --- |
| Pendiente de ejecutar tras integrar este cambio | Pendiente | Pendiente |

## Pruebas de aceptación manual en Android

No se declaran aprobadas. Repetir cada caso en al menos un teléfono y registrar modelo, versión Android, build instalado, resultado, fecha y evidencia sin datos personales.

| ID | Caso | Resultado esperado | Resultado actual |
| --- | --- | --- | --- |
| AT-01 | Instalar y abrir APK | Llega al cuestionario o Inicio, sin cerrarse | Falló según reporte: se cierra al iniciar |
| AT-02 | Elegir cada giro y reabrir app | Giro persiste y muestra opciones correspondientes | Pendiente; bloqueado por AT-01 |
| AT-03 | Crear productos propios sin catálogo inicial | Producto aparece en inventario | Pendiente |
| AT-04 | Vender cantidad fraccionaria de fruta/verdura | Total y existencias se actualizan correctamente | Pendiente |
| AT-05 | Vender ropa: Unidad/Par/Cuarta/Media docena/Docena | Descuenta respectivamente 1/2/3/6/12 prendas por medida | Pendiente en teléfono; reglas aisladas cubiertas solo cuando Actions las ejecute |
| AT-06 | Precio o cantidad inválidos y venta mayor al stock | Rechazo claro; no registra ni descuenta | Pendiente |
| AT-07 | Confirmar venta y volver a abrir | Registro aparece en Historial y existencias persisten | Pendiente |
| AT-08 | Electrodomésticos y Otro | Flujo, unidades y registros corresponden al giro | Pendiente |

## Incidencia bloqueante

- **ID:** BUG-ANDROID-STARTUP-01
- **Severidad:** bloqueante para aceptación y publicación final.
- **Síntoma reportado:** en un HONOR X6b, se muestra el logo de PROCAN y luego la app se cierra.
- **Reproducción disponible:** abrir la app instalada. El informe es del usuario; el equipo de entrega no cuenta con el dispositivo ni el log completo.
- **Causa:** desconocida.
- **Próximo paso verificable:** recopilar `adb logcat` del intento de arranque (sin datos privados), corregir con base en la excepción real, reconstruir el APK y completar AT-01 a AT-08.

## Criterio de aceptación final

Aceptar solo cuando AT-01 a AT-08 se completen en dispositivo, el cierre de arranque esté resuelto y se adjunten resultados reproducibles. No sustituirlos por una compilación verde ni por capturas del visor Windows.
