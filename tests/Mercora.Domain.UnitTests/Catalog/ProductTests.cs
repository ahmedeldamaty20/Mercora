using Mercora.Domain.Entities.Catalog;

namespace Mercora.Domain.UnitTests.Catalog;
public class ProductTests
{
    private static Product CreateProduct()
    {
        return new Product(
            name: "Samsung Galaxy",
            description: "Smartphone",
            price: 1000m,
            quantity: 10,
            imageCover: "cover.jpg",
            brandId: 1,
            categoryId: 1
        );
    }

    [Fact]
    public void Constructor_WithValidData_ShouldCreateProduct()
    {
        // Arrange & Act
        var product = CreateProduct();

        // Assert
        Assert.Equal("Samsung Galaxy", product.Name);
        Assert.Equal(1000m, product.Price);
        Assert.Equal(10, product.Quantity);
        Assert.Equal(1, product.BrandId);
        Assert.Equal(1, product.CategoryId);
        Assert.Empty(product.Images);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void ChangePrice_WithInvalidPrice_ShouldThrow(decimal price)
    {
        // Arrange
        var product = CreateProduct();

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => product.ChangePrice(price));

        Assert.Equal(1000m, product.Price);
    }

    [Fact]
    public void ChangePrice_WithValidPrice_ShouldUpdatePrice()
    {
        var product = CreateProduct();

        product.ChangePrice(1500m);

        Assert.Equal(1500m, product.Price);
    }

    [Fact]
    public void IncreaseStock_WithValidQuantity_ShouldIncreaseStock()
    {
        var product = CreateProduct();

        product.IncreaseStock(5);

        Assert.Equal(15, product.Quantity);
    }

    [Fact]
    public void DecreaseStock_WithValidQuantity_ShouldDecreaseStock()
    {
        var product = CreateProduct();

        product.DecreaseStock(4);

        Assert.Equal(6, product.Quantity);
    }

    [Fact]
    public void DecreaseStock_WithAllQuantity_ShouldReachZero()
    {
        var product = CreateProduct();

        product.DecreaseStock(10);

        Assert.Equal(0, product.Quantity);
    }

    [Fact]
    public void DecreaseStock_WithInsufficientStock_ShouldThrow()
    {
        var product = CreateProduct();

        Assert.Throws<InvalidOperationException>(() => product.DecreaseStock(11));

        Assert.Equal(10, product.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void IncreaseStock_WithInvalidQuantity_ShouldThrow(int quantity)
    {
        var product = CreateProduct();

        Assert.Throws<ArgumentOutOfRangeException>(() => product.IncreaseStock(quantity));

        Assert.Equal(10, product.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void DecreaseStock_WithInvalidQuantity_ShouldThrow(int quantity)
    {
        var product = CreateProduct();

        Assert.Throws<ArgumentOutOfRangeException>(() => product.DecreaseStock(quantity));

        Assert.Equal(10, product.Quantity);
    }

    [Fact]
    public void IncreaseStock_WithOverflow_ShouldThrow()
    {
        var product = CreateProduct();

        Assert.Throws<OverflowException>(() => product.IncreaseStock(int.MaxValue));

        Assert.Equal(10, product.Quantity);
    }

    [Fact]
    public void AddImage_WithValidImage_ShouldAddImage()
    {
        var product = CreateProduct();

        product.AddImage("image.jpg");

        Assert.Contains("image.jpg", product.Images);
    }

    [Fact]
    public void AddImage_WithDuplicateImage_ShouldNotDuplicate()
    {
        var product = CreateProduct();

        product.AddImage("image.jpg");
        product.AddImage("image.jpg");

        Assert.Single(product.Images);
    }

    [Fact]
    public void RemoveImage_WithExistingImage_ShouldRemoveImage()
    {
        var product = CreateProduct();
        product.AddImage("image.jpg");

        product.RemoveImage("image.jpg");

        Assert.Empty(product.Images);
    }
}
