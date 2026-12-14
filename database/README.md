# Base de datos

PROCAN no contiene una base de datos prellenada ni SQL Server. Al iniciar, Services/LocalDatabase.cs crea procan_local.db3 en el almacenamiento privado de la app usando SQLite.

El esquema se define en Models/BusinessProfile.cs, Models/Product.cs y Models/Sale.cs; las reglas de cantidad están en Models/BusinessRules.cs. La documentación del esquema está en docs/modelo-de-datos.md. No se suben archivos de base de datos ni datos reales al repositorio.
