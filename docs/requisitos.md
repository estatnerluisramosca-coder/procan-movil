# Requisitos

Los requisitos describen el comportamiento implementado en el código actual. La verificación de dispositivo queda pendiente mientras no se documente una ejecución de aceptación.

## Funcionales

| ID | Requisito verificable | Estado |
| --- | --- | --- |
| RF-01 | En el primer inicio, la app solicita el tipo de comercio: verduras, frutas, ropa, electrodomésticos u otro. | Implementado |
| RF-02 | La app guarda el tipo elegido localmente y lo reutiliza en inicios posteriores. | Implementado |
| RF-03 | El inventario inicia vacío y permite al comerciante registrar sus propios productos. | Implementado |
| RF-04 | En verduras y frutas, cada producto registra medida, precio y existencias; la venta acepta cantidades fraccionarias de hasta tres decimales. | Implementado |
| RF-05 | En ropa y electrodomésticos, el alta registra nombre y existencias enteras; la medida y el precio se eligen al vender. | Implementado |
| RF-06 | En ventas de ropa, Par descuenta dos artículos, Cuarta tres, Media docena seis y Docena doce; las demás medidas descuentan una unidad por cantidad. | Implementado |
| RF-07 | La venta requiere cantidad positiva, precio positivo y existencias suficientes. | Implementado |
| RF-08 | La venta muestra una confirmación antes de guardar y descontar existencias. | Implementado |
| RF-09 | Tras confirmar, la app guarda la venta y actualiza las existencias en una transacción local. | Implementado |
| RF-10 | La app muestra el resumen de inicio y el historial de ventas. | Implementado |
| RF-11 | La base de datos se crea en el almacenamiento privado de la app y persiste entre cierres normales. | Implementado |
| RF-12 | Si existen tablas del prototipo anterior, la inicialización intenta migrar productos y ventas una sola vez a las tablas nuevas. | Implementado |

## No funcionales

| ID | Requisito verificable | Estado |
| --- | --- | --- |
| RNF-01 | La solución móvil compila para Android API 36 y declara Android 6.0 (API 23) como mínimo. | Compilación verificada por GitHub Actions el 15-12-2026; prueba funcional en teléfono pendiente |
| RNF-02 | La app no requiere conexión a un servidor para guardar y consultar registros locales. | Implementado |
| RNF-03 | Los campos de datos validan límites de longitud, precio y cantidad antes de guardar. | Implementado |
| RNF-04 | El APK de depuración debe instalarse y completar el flujo de cuestionario, inventario, venta e historial en un teléfono. | Pendiente de verificación |
| RNF-05 | El repositorio no debe contener bases reales, credenciales ni claves de publicación. | Regla del repositorio |
| RNF-06 | La documentación identifica las limitaciones de privacidad, recuperación y sincronización de los datos locales. | Documentado |

## Casos de aceptación manual pendientes

Consultar tests/README.md. No existe todavía un proyecto de pruebas automatizadas.
