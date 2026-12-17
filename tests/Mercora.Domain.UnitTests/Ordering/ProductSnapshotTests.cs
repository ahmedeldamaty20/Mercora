using Mercora.Domain.ValueObjects.Ordering;

namespace Mercora.Domain.UnitTests.Ordering;

public class ProductSnapshotTests
{
    private static ProductSnapshot CreateSnapshot(int productId = 1, string productName = "Samsung Galaxy", string productImageCover = "cover.jpg")
    {
        return new ProductSnapshot(productId, productName, productImageCover);
    }

    [Fact]
    public void Constructor_ValidValues_CreatesSnapshot()
    {
        var snapshot = CreateSnapshot();

        Assert.Equal(1, snapshot.ProductId);
        Assert.Equal("Samsung Galaxy", snapshot.ProductName);
        Assert.Equal("cover.jpg", snapshot.ProductImageCover);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_InvalidProductId_ThrowsException(int productId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateSnapshot(productId: productId));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidProductName_ThrowsException(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateSnapshot(productName: name!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidProductImageCover_ThrowsException(string? imageCover)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateSnapshot(productImageCover: imageCover!));
    }

    [Fact]
    public void Constructor_WhitespaceValues_TrimsValues()
    {
        var snapshot = CreateSnapshot(productName: " Samsung Galaxy ", productImageCover: " cover.jpg ");

        Assert.Equal("Samsung Galaxy", snapshot.ProductName);
        Assert.Equal("cover.jpg", snapshot.ProductImageCover);
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var first = CreateSnapshot();
        var second = CreateSnapshot();

        Assert.NotSame(first, second);
        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void Equality_DifferentProductId_AreNotEqual()
    {
        var first = CreateSnapshot();
        var second = CreateSnapshot(productId: 2);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentProductName_AreNotEqual()
    {
        var first = CreateSnapshot();

        var second = CreateSnapshot(productName: "Samsung Galaxy Ultra");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentProductImageCover_AreNotEqual()
    {
        var first = CreateSnapshot();

        var second = CreateSnapshot(productImageCover: "another-cover.jpg");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_NormalizedValues_AreEqual()
    {
        var first = CreateSnapshot();

        var second = CreateSnapshot(productName: " Samsung Galaxy ", productImageCover: " cover.jpg ");

        Assert.Equal(first, second);
    }

    [Fact]
    public void GetHashCode_EqualSnapshots_ReturnsEqualHashCodes()
    {
        var first = CreateSnapshot();
        var second = CreateSnapshot();

        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }
}