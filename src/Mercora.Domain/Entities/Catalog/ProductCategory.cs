using Mercora.Domain.Common;

namespace Mercora.Domain.Entities.Catalog;

public class ProductCategory : BaseEntity
{
    public string Name { get; private set; } = null!;

    private ProductCategory() { }

    public ProductCategory(string name)
    {
        Rename(name);
    }

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
    }
}