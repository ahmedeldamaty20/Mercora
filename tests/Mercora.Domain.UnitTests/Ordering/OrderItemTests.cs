using Mercora.Domain.Entities.Catalog;
using Mercora.Domain.Entities.Ordering;
using Mercora.Domain.ValueObjects.Ordering;
using Xunit;

namespace Mercora.Domain.UnitTests.Ordering;

public class OrderItemTests
{
    private static ProductSnapshot CreateSnapshot()
    {
        return new ProductSnapshot(1, "Samsung Galaxy", "cover.jpg");
    }

    private static OrderItem CreateItem(decimal unitPrice = 100m, int quantity = 2)
    {
        return new OrderItem(CreateSnapshot(), unitPrice, quantity);
    }

    public static TheoryData<decimal> InvalidPrices => new()
    {
        0m,
        -0.01m,
        -100m,
        decimal.MinValue
    };

    public static TheoryData<decimal> InvalidPrecisionPrices => new()
    {
        0.001m,
        10.123m,
        99.999m
    };

    public static TheoryData<decimal> ValidPrices => new()
    {
        0.01m,
        100m,
        100.50m,
        100.99m,
        100.120m
    };

    public static TheoryData<decimal, int, decimal>TotalPriceCases => new()
    {
        { 100m, 1, 100m },
        { 100m, 3, 300m },
        { 199.99m, 3, 599.97m },
        { 0.01m, 3, 0.03m },
        { 10.50m, 2, 21m }
    };

    [Fact]
    public void Constructor_ValidValues_CreatesOrderItem()
    {
        var snapshot = CreateSnapshot();

        var item = new OrderItem(snapshot, 100m, 2);

        Assert.Equal(snapshot, item.Product);
        Assert.Equal(100m, item.UnitPrice);
        Assert.Equal(2, item.Quantity);
        Assert.Equal(200m, item.TotalPrice);
    }

    [Fact]
    public void Constructor_NullProduct_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() => new OrderItem(null!, 100m, 2));
    }

    [Theory]
    [MemberData(nameof(InvalidPrices))]
    public void Constructor_InvalidUnitPrice_ThrowsException(decimal unitPrice)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateItem(unitPrice: unitPrice));
    }

    [Theory]
    [MemberData(nameof(InvalidPrecisionPrices))]
    public void Constructor_InvalidPricePrecision_ThrowsException(decimal unitPrice)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateItem(unitPrice: unitPrice));
    }

    [Theory]
    [MemberData(nameof(ValidPrices))]
    public void Constructor_ValidUnitPrice_PreservesPrice(decimal unitPrice)
    {
        var item = CreateItem(unitPrice: unitPrice);

        Assert.Equal(unitPrice, item.UnitPrice);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void Constructor_InvalidQuantity_ThrowsException(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateItem(quantity: quantity));
    }

    [Fact]
    public void Constructor_MinimumQuantity_Succeeds()
    {
        var item = CreateItem(quantity: 1);

        Assert.Equal(1, item.Quantity);
        Assert.Equal(100m, item.TotalPrice);
    }

    [Fact]
    public void Constructor_MaximumQuantity_Succeeds()
    {
        var item = CreateItem(unitPrice: 1m, quantity: int.MaxValue);

        Assert.Equal(int.MaxValue, item.Quantity);
        Assert.Equal(2_147_483_647m, item.TotalPrice);
    }

    [Fact]
    public void Constructor_TotalExceedsDecimalRange_ThrowsException()
    {
        Assert.Throws<OverflowException>(() => CreateItem(unitPrice: decimal.MaxValue, quantity: 2));
    }

    [Fact]
    public void Constructor_TotalEqualsDecimalMaxValue_Succeeds()
    {
        var item = CreateItem(unitPrice: decimal.MaxValue, quantity: 1);

        Assert.Equal(decimal.MaxValue, item.TotalPrice);
    }

    [Theory]
    [MemberData(nameof(TotalPriceCases))]
    public void TotalPrice_ValidPriceAndQuantity_ReturnsCorrectTotal(decimal unitPrice, int quantity, decimal expectedTotal)
    {
        var item = CreateItem(unitPrice, quantity);

        Assert.Equal(expectedTotal, item.TotalPrice);
    }

    [Fact]
    public void Product_CatalogChanges_PreserveHistoricalData()
    {
        var product = new Product("Samsung Galaxy", "Smartphone", 100m, 10, "cover.jpg", 1, 1);

        var snapshot = new ProductSnapshot(1, product.Name, product.ImageCover);

        var item = new OrderItem(snapshot, product.Price, 2);

        product.Rename("Samsung Galaxy Updated");
        product.ChangePrice(150m);
        product.ChangeImageCover("new-cover.jpg");

        Assert.Equal("Samsung Galaxy", item.Product.ProductName);

        Assert.Equal("cover.jpg", item.Product.ProductImageCover);

        Assert.Equal(100m, item.UnitPrice);
        Assert.Equal(200m, item.TotalPrice);
    }
}