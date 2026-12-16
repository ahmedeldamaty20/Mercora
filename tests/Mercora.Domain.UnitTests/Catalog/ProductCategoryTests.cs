using Mercora.Domain.Entities.Catalog;

namespace Mercora.Domain.UnitTests.Catalog;
public class ProductCategoryTests
{
    [Fact]
    public void Constructor_WithValidName_ShouldCreateCategory()
    {
        var category = new ProductCategory("  Electronics  ");

        Assert.Equal("Electronics", category.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidName_ShouldThrow(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() => new ProductCategory(name!));
    }

    [Fact]
    public void Rename_WithValidName_ShouldUpdateName()
    {
        var category = new ProductCategory("Electronics");

        category.Rename("  Smartphones  ");

        Assert.Equal("Smartphones", category.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_WithInvalidName_ShouldPreserveName(string? name)
    {
        var category = new ProductCategory("Electronics");

        Assert.ThrowsAny<ArgumentException>(() => category.Rename(name!));

        Assert.Equal("Electronics", category.Name);
    }
}
