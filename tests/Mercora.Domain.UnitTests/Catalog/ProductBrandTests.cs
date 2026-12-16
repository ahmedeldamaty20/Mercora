using Mercora.Domain.Entities.Catalog;

namespace Mercora.Domain.UnitTests.Catalog;
public class ProductBrandTests
{
    private static ProductBrand CreateBrand()
    {
        return new ProductBrand("Samsung", "samsung.jpg");
    }

    [Fact]
    public void Constructor_WithValidData_ShouldCreateBrand()
    {
        var brand = CreateBrand();

        Assert.Equal("Samsung", brand.Name);
        Assert.Equal("samsung.jpg", brand.ImageCover);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidName_ShouldThrow(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new ProductBrand(name!, "samsung.jpg"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidImage_ShouldThrow(string? image)
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new ProductBrand("Samsung", image!));
    }

    [Fact]
    public void Rename_WithValidName_ShouldUpdateName()
    {
        var brand = CreateBrand();

        brand.Rename("  Apple  ");

        Assert.Equal("Apple", brand.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_WithInvalidName_ShouldPreserveName(string? name)
    {
        var brand = CreateBrand();

        Assert.ThrowsAny<ArgumentException>(
            () => brand.Rename(name!));

        Assert.Equal("Samsung", brand.Name);
    }

    [Fact]
    public void ChangeImageCover_WithValidImage_ShouldUpdateImage()
    {
        var brand = CreateBrand();

        brand.ChangeImageCover("  apple.jpg  ");

        Assert.Equal("apple.jpg", brand.ImageCover);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangeImageCover_WithInvalidImage_ShouldThrow(
        string? image)
    {
        var brand = CreateBrand();

        Assert.ThrowsAny<ArgumentException>(
            () => brand.ChangeImageCover(image!));

        Assert.Equal("samsung.jpg", brand.ImageCover);
    }
}
