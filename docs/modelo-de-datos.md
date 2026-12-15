# Modelo de datos local

La base SQLite procan_local.db3 se crea en el almacenamiento privado de Android cuando el servicio LocalDatabase se usa por primera vez. El esquema se define mediante los modelos C# de src/PROCAN.Movil/Models/; no se mantiene un segundo SQL de creación para evitar duplicar la definición.

## Tablas actuales

| Tabla | Clave | Campos relevantes | Uso |
| --- | --- | --- | --- |
| merchant_profile_v2 | Id (valor 1) | BusinessType | Guarda el giro elegido en el cuestionario. |
| products_v2 | Id autoincremental | Name, Unit, PriceCents, StockMilli, UpdatedAt | Inventario creado por el comerciante. |
| sales_v2 | Id autoincremental | ProductId, ProductName, Unit, UnitPriceCents, QuantityMilli, SoldAt | Historial con una copia del nombre, medida y precio de la venta. |

## Precisión y relaciones

- PriceCents y UnitPriceCents almacenan centavos como enteros.
- StockMilli y QuantityMilli almacenan cantidad en milésimas; las propiedades C# Stock y Quantity convierten a decimal.
- Sale.ProductId identifica el producto vendido a nivel de aplicación. El modelo actual no declara una restricción SQL FOREIGN KEY.
- El total de la venta se calcula a partir del precio unitario en centavos y la cantidad.

## Migración

Al inicializar, el código busca las tablas antiguas products y sales. Si existen y las tablas nuevas están vacías, copia sus registros a products_v2 y sales_v2, asignando Unidad como medida anterior.

## Privacidad y recuperación

La base está dentro del sandbox privado de la app, no cifrada adicionalmente ni sincronizada. Android la elimina si se desinstala la app o se borran sus datos. No se deben subir bases con información real a GitHub.

El diagrama está en diagramas/modelo-de-datos.md.
