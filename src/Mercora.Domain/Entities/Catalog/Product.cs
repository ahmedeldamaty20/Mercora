using Mercora.Domain.Common;

namespace Mercora.Domain.Entities.Catalog;

public class Product : BaseEntity
{
    private readonly List<string> _images = [];

    public string Name { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public decimal Price { get; private set; }

    public int Quantity { get; private set; }

    public string ImageCover { get; private set; } = null!;

    public IReadOnlyCollection<string> Images => _images.AsReadOnly();

    public int BrandId { get; private set; }

    public int CategoryId { get; private set; }

    private Product() { }

    public Product(string name, string description, decimal price, int quantity, string imageCover, int brandId, int categoryId)
    {
        Rename(name);
        ChangeDescription(description);
        ChangePrice(price);
        ChangeImageCover(imageCover);
        ChangeBrand(brandId);
        ChangeCategory(categoryId);

        if (quantity < 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        Quantity = quantity;
    }

    public void Rename(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Name = name.Trim();
    }

    public void ChangeDescription(string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        Description = description.Trim();
    }

    public void ChangePrice(decimal price)
    {
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price), "Product price must be greater than zero.");

        MoneyPrecision.Validate(price, nameof(price));

        Price = price;
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        Quantity = checked(Quantity + quantity);
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        if (quantity > Quantity)
            throw new InvalidOperationException("Insufficient stock.");

        Quantity -= quantity;
    }

    public void ChangeImageCover(string imageCover)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(imageCover);

        ImageCover = imageCover.Trim();
    }

    public void AddImage(string image)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(image);

        image = image.Trim();

        if (_images.Contains(image))
            return;

        _images.Add(image);
    }

    public void RemoveImage(string image)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(image);

        _images.Remove(image.Trim());
    }

    public void ChangeBrand(int brandId)
    {
        if (brandId <= 0)
            throw new ArgumentOutOfRangeException(nameof(brandId));

        BrandId = brandId;
    }

    public void ChangeCategory(int categoryId)
    {
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId));

        CategoryId = categoryId;
    }
}
