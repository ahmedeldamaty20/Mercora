using Mercora.Domain.Entities.Catalog;

// MethodName_Scenario_ExpectedBehavior
// Ex: ChangePrice_WithNegativePrice_ShouldThrow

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

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidName_ShouldThrow(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Product(
                name!,
                "Smartphone",
                1000m,
                10,
                "cover.jpg",
                1,
                1
            )
        );
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public void Constructor_WithInvalidPrice_ShouldThrow(decimal price)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Product(
                "Samsung Galaxy",
                "Smartphone",
                price,
                10,
                "cover.jpg",
                1,
                1
            )
        );
    }

    [Fact]
    public void Constructor_WithNegativeQuantity_ShouldThrow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Product(
                "Samsung Galaxy",
                "Smartphone",
                1000m,
                -1,
                "cover.jpg",
                1,
                1
            )
        );
    }

    [Fact]
    public void Constructor_WithZeroQuantity_ShouldCreateProduct()
    {
        var product = new Product(
            "Samsung Galaxy",
            "Smartphone",
            1000m,
            0,
            "cover.jpg",
            1,
            1
        );

        Assert.Equal(0, product.Quantity);
    }

    [Fact]
    public void Rename_WithValidName_ShouldUpdateName()
    {
        var product = CreateProduct();

        product.Rename("iPhone 17");

        Assert.Equal("iPhone 17", product.Name);
    }

    [Fact]
    public void Rename_WithSurroundingWhitespace_ShouldTrimName()
    {
        var product = CreateProduct();

        product.Rename("  iPhone 17  ");

        Assert.Equal("iPhone 17", product.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_WithInvalidName_ShouldPreserveName(string? name)
    {
        var product = CreateProduct();

        Assert.ThrowsAny<ArgumentException>(() => product.Rename(name!));

        Assert.Equal("Samsung Galaxy", product.Name);
    }

    [Fact]
    public void ChangeDescription_WithValidDescription_ShouldUpdate()
    {
        var product = CreateProduct();

        product.ChangeDescription("  New description  ");

        Assert.Equal("New description", product.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangeDescription_WithInvalidDescription_ShouldThrow(string? description)
    {
        var product = CreateProduct();

        Assert.ThrowsAny<ArgumentException>(() => product.ChangeDescription(description!));

        Assert.Equal("Smartphone", product.Description);
    }

    [Fact]
    public void ChangeImageCover_WithValidImage_ShouldUpdateCover()
    {
        var product = CreateProduct();

        product.ChangeImageCover("  new-cover.jpg  ");

        Assert.Equal("new-cover.jpg", product.ImageCover);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangeImageCover_WithInvalidImage_ShouldThrow(string? image)
    {
        var product = CreateProduct();

        Assert.ThrowsAny<ArgumentException>(() => product.ChangeImageCover(image!));

        Assert.Equal("cover.jpg", product.ImageCover);
    }

    [Fact]
    public void ChangeBrand_WithValidId_ShouldUpdateBrand()
    {
        var product = CreateProduct();

        product.ChangeBrand(5);

        Assert.Equal(5, product.BrandId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ChangeBrand_WithInvalidId_ShouldThrow(int brandId)
    {
        var product = CreateProduct();

        Assert.Throws<ArgumentOutOfRangeException>(() => product.ChangeBrand(brandId));

        Assert.Equal(1, product.BrandId);
    }

    [Fact]
    public void ChangeCategory_WithValidId_ShouldUpdateCategory()
    {
        var product = CreateProduct();

        product.ChangeCategory(5);

        Assert.Equal(5, product.CategoryId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void ChangeCategory_WithInvalidId_ShouldThrow(int categoryId)
    {
        var product = CreateProduct();

        Assert.Throws<ArgumentOutOfRangeException>(() => product.ChangeCategory(categoryId));

        Assert.Equal(1, product.CategoryId);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void AddImage_WithInvalidImage_ShouldThrow(string? image)
    {
        var product = CreateProduct();

        Assert.ThrowsAny<ArgumentException>(() => product.AddImage(image!));

        Assert.Empty(product.Images);
    }

    [Fact]
    public void AddImage_WithWhitespace_ShouldTrimImage()
    {
        var product = CreateProduct();

        product.AddImage("  image.jpg  ");

        Assert.Equal("image.jpg", Assert.Single(product.Images));
    }

    [Fact]
    public void RemoveImage_WithNonExistingImage_ShouldPreserveImages()
    {
        var product = CreateProduct();
        product.AddImage("image.jpg");

        product.RemoveImage("missing.jpg");

        Assert.Equal("image.jpg", Assert.Single(product.Images));
    }

    [Fact]
    public void Images_WhenExposed_ShouldNotAllowExternalMutation()
    {
        var product = CreateProduct();
        product.AddImage("image.jpg");

        if (product.Images is ICollection<string> collection)
        {
            Assert.Throws<NotSupportedException>(() => collection.Add("unauthorized.jpg"));
        }

        Assert.Equal("image.jpg", Assert.Single(product.Images));
    }

    [Fact]
    public void ChangePrice_InvalidPrecision_PreservesState()
    {
        var product = CreateProduct();

        var originalPrice = product.Price;

        Assert.Throws<ArgumentOutOfRangeException>(() => product.ChangePrice(100.123m));

        Assert.Equal(originalPrice, product.Price);
    }

    [Fact]
    public void ChangePrice_ValidPrecision_UpdatesPrice()
    {
        var product = CreateProduct();

        product.ChangePrice(100.99m);

        Assert.Equal(100.99m, product.Price);
    }
}
