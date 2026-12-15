# PROCAN — vista previa para comerciantes

Demostración de escritorio hecha con Windows Forms y .NET Framework 4.8, el mismo tipo de proyecto que PROCAN ya usaba. Sirve para revisar los pasos y la apariencia en Visual Studio antes de preparar la app móvil.

## Abrir

1. Abre `PROCAN.Visor.sln` en Visual Studio.
2. Presiona **F5**.

No usa MAUI, Android, emulador ni paquetes NuGet.

## Qué incluye

- Un cuestionario inicial para elegir verduras, frutas, ropa y telas, electrodomésticos u otro comercio.
- El inventario inicia vacío. Cada comerciante agrega sus propios productos.
- Verduras y frutas conservan su flujo: cada producto se registra con su medida, precio y existencias; se permiten cantidades fraccionadas en la venta.
- Para ropa y electrodomésticos, Agregar producto pide solo el nombre y cuántos hay. Durante cada venta se elige la medida (por ejemplo unidad, par, cuarta o docena) y el precio.
- En ropa, electrodomésticos y otros comercios se usan cantidades enteras.
- Inicio, productos, registro de venta e historial con búsqueda y filtro por fechas.
- Avisos y confirmaciones con colores y texto legible, además del logo enviado.

Esta es una vista previa: los productos, ventas y el comercio elegido se mantienen solo mientras está abierta. Todavía no es una app móvil ni guarda información local. El almacenamiento SQLite y la preparación del instalable móvil corresponden a una etapa posterior de desarrollo.
