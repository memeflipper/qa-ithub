using Microsoft.VisualStudio.TestTools.UnitTesting;
using OrderPricing;

namespace OrderPricing.Tests;

[TestClass]
public class PriceCalculatorTests
{
    [TestMethod]
    public void RegularOrder_1000WithoutLoyalty_TotalIs1300()
    {
        // Arrange: данные и ожидание, рассчитанное по требованиям.
        decimal subtotal = 1000m;
        decimal expected = 1300m;

        // Act: один вызов проверяемого поведения.
        decimal actual = PriceCalculator.CalculateTotal(subtotal, false, false);

        // Assert: сравнение ожидания и результата.
        Assert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void ZeroPaysDelivery()
    {
        decimal total = PriceCalculator.CalculateTotal(0m, false, false);
        Assert.AreEqual(300m, total);
    }

    [TestMethod]
    public void BelowFreeShipping()
    {
        decimal total = PriceCalculator.CalculateTotal(3999.99m, false, false);
        Assert.AreEqual(4299.99m, total);
    }

    [TestMethod]
    public void FreeShippingWithCard()
    {
        decimal total = PriceCalculator.CalculateTotal(4000m, true, false);
        Assert.AreEqual(3600m, total);
    }

    [TestMethod]
    public void AboveFreeShipping()
    {
        decimal total = PriceCalculator.CalculateTotal(4000.01m, false, false);
        Assert.AreEqual(4000.01m, total);
    }

    [TestMethod]
    public void BelowBulkDiscount()
    {
        decimal total = PriceCalculator.CalculateTotal(4999.99m, false, false);
        Assert.AreEqual(4999.99m, total);
    }

    [TestMethod]
    public void AtBulkDiscount()
    {
        decimal total = PriceCalculator.CalculateTotal(5000m, false, false);
        Assert.AreEqual(4750m, total);
    }

    [TestMethod]
    public void AboveBulkDiscount()
    {
        decimal total = PriceCalculator.CalculateTotal(5000.01m, false, false);
        Assert.AreEqual(4750.01m, total);
    }

    [TestMethod]
    public void CardWinsOverBulkDiscount()
    {
        decimal total = PriceCalculator.CalculateTotal(6000m, true, false);
        Assert.AreEqual(5400m, total);
    }

    [TestMethod]
    public void ExpressBelowThreshold()
    {
        decimal total = PriceCalculator.CalculateTotal(920m, false, true);
        Assert.AreEqual(1420m, total);
    }

    [TestMethod]
    public void ExpressAtFreeShipping()
    {
        decimal total = PriceCalculator.CalculateTotal(4000m, false, true);
        Assert.AreEqual(4500m, total);
    }

    [TestMethod]
    public void RoundUpHalfCentWithCard()
    {
        decimal total = PriceCalculator.CalculateTotal(10.05m, true, false);
        Assert.AreEqual(309.05m, total);
    }

    [TestMethod]
    public void MaxAccepted()
    {
        decimal total = PriceCalculator.CalculateTotal(100000m, false, false);
        Assert.AreEqual(95000m, total);
    }

    [TestMethod]
    public void BelowMinimumRejected()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => PriceCalculator.CalculateTotal(-0.01m, false, false));
    }

    [TestMethod]
    public void AboveMaximumRejected()
    {
        Assert.ThrowsException<ArgumentOutOfRangeException>(
            () => PriceCalculator.CalculateTotal(100000.01m, false, false));
    }
}
