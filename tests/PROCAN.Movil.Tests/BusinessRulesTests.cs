using PROCAN.Movil.Models;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PROCAN.Movil.Tests;

[TestClass]
public sealed class BusinessRulesTests
{
    [DataTestMethod]
    [DataRow("Ropa", "Unidad", 1.0)]
    [DataRow("Ropa", "Par", 2.0)]
    [DataRow("Ropa", "Cuarta", 3.0)]
    [DataRow("Ropa", "Media docena", 6.0)]
    [DataRow("Ropa", "Docena", 12.0)]
    [DataRow("Electrodomésticos", "Par", 2.0)]
    [DataRow("Electrodomésticos", "Juego", 1.0)]
    public void StockFactor_ReturnsConfiguredPhysicalItemCount(string businessType, string unit, double expected)
    {
        Assert.AreEqual((decimal)expected, BusinessRules.StockFactor(businessType, unit));
    }

    [DataTestMethod]
    [DataRow("Verduras", "Docena")]
    [DataRow("Frutas", "Par")]
    [DataRow("Otro", "Docena")]
    public void NonClothingSales_DoNotConvertSelectedUnitToClothingStock(string businessType, string unit)
    {
        Assert.AreEqual(1m, BusinessRules.StockFactor(businessType, unit));
    }

    [TestMethod]
    public void ClothingAndApplianceSalesSetPriceAndMeasureAtSale()
    {
        Assert.IsTrue(BusinessRules.SetsSaleDetailsAtSale("Ropa"));
        Assert.IsTrue(BusinessRules.SetsSaleDetailsAtSale("Electrodomésticos"));
        Assert.IsFalse(BusinessRules.SetsSaleDetailsAtSale("Verduras"));
    }

    [TestMethod]
    public void FractionalQuantitiesAreLimitedToProduce()
    {
        Assert.IsTrue(BusinessRules.AllowsFractionalQuantity("Verduras"));
        Assert.IsTrue(BusinessRules.AllowsFractionalQuantity("Frutas"));
        Assert.IsFalse(BusinessRules.AllowsFractionalQuantity("Ropa"));
        Assert.IsFalse(BusinessRules.AllowsFractionalQuantity("Electrodomésticos"));
    }

    [TestMethod]
    public void ClothingOffersTheMarketSaleMeasures()
    {
        CollectionAssert.AreEqual(
            new[] { "Unidad", "Par", "Cuarta", "Media docena", "Docena", "Personalizada" },
            BusinessRules.SaleUnits("Ropa"));
    }
}
