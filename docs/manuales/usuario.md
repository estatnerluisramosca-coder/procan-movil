# Manual breve de uso

## Primera apertura

Responde el cuestionario seleccionando el tipo de comercio. La selección queda en el teléfono y define las opciones de venta.

## Registrar productos

En **Productos**, crea los artículos que realmente vende el puesto. El inventario no viene precargado.

- Verduras y frutas: registra medida, precio y existencias.
- Ropa y electrodomésticos: registra nombre y cantidad entera de artículos; medida y precio se eligen en el momento de vender.

## Registrar una venta

En **Vender**, selecciona el producto, indica medida, cantidad y precio cuando el giro lo requiera, revisa el total y confirma. La confirmación registra la venta y descuenta existencias.

Para verduras y frutas se admiten cantidades fraccionarias. Para ropa y electrodomésticos la cantidad vendida debe ser entera; las medidas Par, Cuarta, Media docena y Docena aplican los factores definidos en Models/BusinessRules.cs: 2, 3, 6 y 12 artículos, respectivamente.

## Consultar registros

**Inicio** muestra el resumen del puesto y **Historial** lista las ventas guardadas. Los datos permanecen al cerrar la app, pero no se sincronizan ni se recuperan tras desinstalar o borrar los datos de PROCAN.
