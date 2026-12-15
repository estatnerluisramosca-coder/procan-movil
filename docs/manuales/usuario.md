# Manual de usuario

## Estado de esta guía

Este manual describe el flujo diseñado para la aplicación Android. La app se cierra durante el arranque en el teléfono reportado y aún no hay aceptación funcional en Android; por eso estos pasos no deben tomarse como una confirmación de que el APK está listo para uso diario. Las capturas disponibles son de referencia de la vista previa de Windows Forms, no de Android ni de la última compilación móvil.

### Capturas de referencia de Windows

![Cuestionario de tipo de comercio en la vista previa de Windows](imagenes/procan-01-cuestionario.jpg)

![Pantalla Inicio en la vista previa de Windows](imagenes/procan-02-inicio.jpg)

![Inventario vacío y botón para agregar productos en la vista previa de Windows](imagenes/procan-03-productos.jpg)

La vista previa de Windows es un programa de escritorio independiente. Sus productos y ventas se conservan solo mientras está abierto; no se sincroniza con el teléfono ni es evidencia de funcionamiento del APK.

## Primera apertura

Al abrir por primera vez, selecciona **Verduras**, **Frutas**, **Ropa y telas**, **Electrodomésticos** u **Otro comercio**. El giro elegido adapta las medidas que aparecen al registrar una venta. En el código móvil, el perfil se guarda localmente; su recuperación tras cerrar y reabrir debe verificarse cuando se resuelva el arranque en Android.

## Registrar productos

Entra a **Productos** y pulsa **Agregar producto**. El inventario comienza vacío.

- Verduras y frutas: escribe nombre, medida, precio por esa medida y existencias. Se permiten hasta tres decimales en existencias.
- Ropa y electrodomésticos: escribe nombre y cantidad entera de artículos. No se pide medida ni precio aquí; ambos se definen al vender.
- Para editar un producto, tócala en la lista. La versión actual no ofrece borrar productos.

## Registrar una venta

En **Vender**, elige el producto y completa los datos que aparecen:

- Verduras y frutas: usa la medida, el precio y las existencias configuradas en el producto. Escribe la cantidad que vendes; se admiten fracciones hasta tres decimales.
- Ropa y electrodomésticos: elige la medida de esta venta, escribe su precio y anota cuántas de esas medidas vendiste. La cantidad vendida debe ser entera.
- Revisa el total y pulsa **Confirmar venta**. Aparece una confirmación; al aceptarla, el código guarda el registro y actualiza las existencias dentro de una transacción local.

Para ropa, `BusinessRules.StockFactor` define: Unidad = 1 artículo, Par = 2, Cuarta = 3, Media docena = 6 y Docena = 12. Por ejemplo, vender una Cuarta descuenta tres artículos y vender una Docena descuenta doce. La regla se verifica con pruebas unitarias en `tests/PROCAN.Movil.Tests/`.

## Consultar registros

**Inicio** muestra el resumen del puesto y **Historial** lista las ventas guardadas. En la implementación, los datos se almacenan en SQLite dentro del espacio privado de la app. No se sincronizan con otros teléfonos. Android elimina esos datos al desinstalar la app o borrar sus datos. La persistencia real debe confirmarse con pruebas en dispositivo, aún pendientes.
