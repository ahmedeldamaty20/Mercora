using Mercora.Domain.Common;

namespace Mercora.Domain.Entities.Catalog;

public class ProductBrand : BaseEntity
{
    public string Name { get; private set; } = null!;

    public string ImageCover { get; private set; } = null!;

    private ProductBrand() { }

    public ProductBrand(string name, string imageCover)
    {
        Rename(name);
        ChangeImageCover(imageCover);
    }

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
    }

    public void ChangeImageCover(string imageCover)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imageCover);

        ImageCover = imageCover.Trim();
    }
}