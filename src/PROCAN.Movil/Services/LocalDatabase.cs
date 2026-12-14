using PROCAN.Movil.Models;
using Microsoft.Maui.Storage;
using SQLite;

namespace PROCAN.Movil.Services;

/// <summary>Base SQLite privada del teléfono. Cada cambio se guarda al confirmarlo.</summary>
public sealed class LocalDatabase
{
    private readonly SQLiteAsyncConnection _db;
    private readonly Task _ready;

    public LocalDatabase()
    {
        var path = Path.Combine(FileSystem.AppDataDirectory, "procan_local.db3");
        _db = new SQLiteAsyncConnection(path);
        _ready = InitializeAsync();
    }

    private async Task InitializeAsync()
    {
        await _db.CreateTableAsync<BusinessProfile>();
        await _db.CreateTableAsync<Product>();
        await _db.CreateTableAsync<Sale>();
        await MigrateFirstPrototypeAsync();
    }

    private async Task MigrateFirstPrototypeAsync()
    {
        // The previous draft used separate legacy tables. Copy their rows once if they exist,
        // so installing this version over a test build does not silently lose local records.
        var oldProducts = await _db.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='products'");
        var newProducts = await _db.Table<Product>().CountAsync();
        if (oldProducts > 0 && newProducts == 0)
        {
            await _db.ExecuteAsync(
                "INSERT OR IGNORE INTO products_v2 (Id, Name, Unit, PriceCents, StockMilli, UpdatedAt) " +
                "SELECT Id, Name, 'Unidad', PriceCents, Stock * 1000, UpdatedAt FROM products");
        }

        var oldSales = await _db.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='sales'");
        var newSales = await _db.Table<Sale>().CountAsync();
        if (oldSales > 0 && newSales == 0)
        {
            await _db.ExecuteAsync(
                "INSERT OR IGNORE INTO sales_v2 (Id, ProductId, ProductName, Unit, UnitPriceCents, QuantityMilli, SoldAt) " +
                "SELECT Id, ProductId, ProductName, 'Unidad', UnitPriceCents, Quantity * 1000, SoldAt FROM sales");
        }
    }

    public async Task<BusinessProfile?> GetProfileAsync()
    {
        await _ready;
        return await _db.FindAsync<BusinessProfile>(1);
    }

    public async Task SaveProfileAsync(string businessType)
    {
        await _ready;
        if (!new[] { "Verduras", "Frutas", "Ropa", "Electrodomésticos", "Otro" }.Contains(businessType))
            throw new InvalidOperationException("Elige el tipo de comercio para continuar.");
        await _db.InsertOrReplaceAsync(new BusinessProfile { Id = 1, BusinessType = businessType });
    }

    public async Task<List<Product>> GetProductsAsync()
    {
        await _ready;
        return await _db.Table<Product>().OrderBy(x => x.Name).ToListAsync();
    }

    public async Task SaveProductAsync(Product product, string businessType)
    {
        await _ready;
        product.Name = product.Name.Trim();
        if (product.Name.Length is < 1 or > 80)
            throw new InvalidOperationException("El nombre debe tener entre 1 y 80 caracteres.");
        if (product.Stock < 0 || product.Stock > 1_000_000m || product.Stock * 1000m != decimal.Truncate(product.Stock * 1000m))
            throw new InvalidOperationException("Revisa las existencias. Puedes usar hasta tres decimales.");

        var saleDetailsAtSale = BusinessRules.SetsSaleDetailsAtSale(businessType);
        if (saleDetailsAtSale)
        {
            product.Unit = string.Empty;
            product.PriceCents = 0;
            if (product.Stock != decimal.Truncate(product.Stock))
                throw new InvalidOperationException("Para este comercio, anota las existencias como una cantidad entera.");
        }
        else
        {
            product.Unit = product.Unit.Trim();
            if (product.Unit.Length is < 1 or > 40)
                throw new InvalidOperationException("Elige o escribe la medida del producto.");
            if (product.PriceCents is < 1 or > 100_000_000)
                throw new InvalidOperationException("Escribe un precio mayor a cero, con hasta dos decimales.");
            if (!BusinessRules.AllowsFractionalQuantity(businessType) && product.Stock != decimal.Truncate(product.Stock))
                throw new InvalidOperationException("Escribe las existencias como una cantidad entera.");
        }

        var products = await _db.Table<Product>().ToListAsync();
        var duplicate = products.Any(x => x.Id != product.Id &&
            string.Equals(x.Name, product.Name, StringComparison.OrdinalIgnoreCase) &&
            (saleDetailsAtSale || string.Equals(x.Unit, product.Unit, StringComparison.OrdinalIgnoreCase)));
        if (duplicate)
            throw new InvalidOperationException(saleDetailsAtSale
                ? "Ya existe un producto con ese nombre. Edita el que ya está registrado."
                : "Ese producto ya está registrado con la misma medida. Puedes editarlo desde Inventario.");

        product.UpdatedAt = DateTime.Now;
        if (product.Id == 0) await _db.InsertAsync(product);
        else await _db.UpdateAsync(product);
    }

    public async Task<List<Sale>> GetSalesAsync()
    {
        await _ready;
        return await _db.Table<Sale>().OrderByDescending(x => x.SoldAt).ToListAsync();
    }

    public async Task RegisterSaleAsync(int productId, string unit, decimal quantity, long enteredPriceCents, string businessType)
    {
        await _ready;
        if (string.IsNullOrWhiteSpace(unit) || unit.Trim().Length > 40) throw new InvalidOperationException("Elige una medida de venta de hasta 40 caracteres.");
        if (quantity <= 0 || quantity > 1_000_000m || quantity * 1000m != decimal.Truncate(quantity * 1000m))
            throw new InvalidOperationException("Escribe una cantidad mayor a cero con hasta tres decimales.");
        if (!BusinessRules.AllowsFractionalQuantity(businessType) && quantity != decimal.Truncate(quantity))
            throw new InvalidOperationException("Para este comercio, usa una cantidad entera.");
        if (enteredPriceCents <= 0 || enteredPriceCents > 100_000_000)
            throw new InvalidOperationException("Escribe un precio de venta mayor a cero.");

        var stockUsed = quantity * BusinessRules.StockFactor(businessType, unit);
        var stockUsedMilli = decimal.ToInt64(decimal.Round(stockUsed * 1000m, MidpointRounding.AwayFromZero));
        var quantityMilli = decimal.ToInt64(decimal.Round(quantity * 1000m, MidpointRounding.AwayFromZero));

        await _db.RunInTransactionAsync(connection =>
        {
            var product = connection.Find<Product>(productId)
                ?? throw new InvalidOperationException("El producto ya no está disponible.");
            var priceCents = BusinessRules.SetsSaleDetailsAtSale(businessType) ? enteredPriceCents : product.PriceCents;
            if (!BusinessRules.SetsSaleDetailsAtSale(businessType) && !string.Equals(unit, product.Unit, StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("La medida elegida no coincide con el producto.");
            if (product.StockMilli < stockUsedMilli)
            {
                var stockUnit = BusinessRules.SetsSaleDetailsAtSale(businessType) ? "artículos" : product.Unit;
                throw new InvalidOperationException($"Solo quedan {BusinessRules.FormatQuantity(product.Stock)} {stockUnit} disponibles.");
            }

            connection.Insert(new Sale
            {
                ProductId = product.Id,
                ProductName = product.Name,
                Unit = unit.Trim(),
                UnitPriceCents = priceCents,
                QuantityMilli = quantityMilli,
                SoldAt = DateTime.Now
            });
            product.StockMilli -= stockUsedMilli;
            product.UpdatedAt = DateTime.Now;
            connection.Update(product);
        });
    }
}
