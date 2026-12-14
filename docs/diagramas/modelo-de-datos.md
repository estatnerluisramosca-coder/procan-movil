# Diagrama del modelo de datos

~~~mermaid
erDiagram
    BUSINESS_PROFILE {
        int Id PK
        string BusinessType
    }
    PRODUCT {
        int Id PK
        string Name
        string Unit
        int64 PriceCents
        int64 StockMilli
        datetime UpdatedAt
    }
    SALE {
        int Id PK
        int ProductId
        string ProductName
        string Unit
        int64 UnitPriceCents
        int64 QuantityMilli
        datetime SoldAt
    }
    PRODUCT ||--o{ SALE : "referencia lógica por ProductId"
~~~

La relación entre venta y producto no está definida como clave foránea SQL en el esquema actual. Sale conserva una copia de datos comerciales para mostrar el historial.
