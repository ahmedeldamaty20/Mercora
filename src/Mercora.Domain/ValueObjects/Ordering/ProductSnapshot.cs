namespace Mercora.Domain.ValueObjects.Ordering;

public sealed record ProductSnapshot
{
    public int ProductId { get; }

    public string ProductName { get; }

    public string ProductImageCover { get; }

    public ProductSnapshot(int productId, string productName, string productImageCover)
    {
        if (productId <= 0)
            throw new ArgumentOutOfRangeException(nameof(productId));

        ArgumentException.ThrowIfNullOrWhiteSpace(productName);

        ArgumentException.ThrowIfNullOrWhiteSpace(productImageCover);

        ProductId = productId;
        ProductName = productName.Trim();
        ProductImageCover = productImageCover.Trim();
    }
}