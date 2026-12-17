namespace Mercora.Domain.Entities.Basket;

public sealed class Basket
{
    private readonly List<BasketItem> _items = [];

    public string Id { get; }

    public IReadOnlyCollection<BasketItem> Items => _items.AsReadOnly();

    public bool IsEmpty => _items.Count == 0;

    public Basket(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);

        Id = id;
    }

    public void AddItem(int productId, int quantity)
    {
        ValidateProductId(productId);

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        var existingItem = FindItem(productId);

        if (existingItem is not null)
        {
            existingItem.IncreaseQuantity(quantity);
            return;
        }

        _items.Add(new BasketItem(productId, quantity));
    }

    public void UpdateQuantity(int productId, int quantity)
    {
        ValidateProductId(productId);

        if (quantity < 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        if (quantity == 0)
        {
            RemoveItem(productId);
            return;
        }

        var existingItem = FindItem(productId);

        if (existingItem is null)
            throw new InvalidOperationException("Product does not exist in the basket.");

        existingItem.ChangeQuantity(quantity);
    }

    public void RemoveItem(int productId)
    {
        ValidateProductId(productId);

        var existingItem = FindItem(productId);

        if (existingItem is not null)
            _items.Remove(existingItem);
    }

    public void Clear()
    {
        _items.Clear();
    }

    public long GetTotalQuantity()
    {
        return _items.Sum(item => (long)item.Quantity);
    }

    public void MergeFrom(Basket source)
    {
        ArgumentNullException.ThrowIfNull(source);

        if (string.Equals(Id, source.Id, StringComparison.Ordinal))
            throw new InvalidOperationException("A basket cannot be merged with itself.");

        // Validate all resulting quantities before mutation.
        foreach (var sourceItem in source.Items)
        {
            var existingItem = FindItem(sourceItem.ProductId);

            if (existingItem is not null)
            {
                _ = checked(existingItem.Quantity + sourceItem.Quantity);
            }
        }

        // Apply the merge only after validation succeeds.
        foreach (var sourceItem in source.Items)
        {
            AddItem(sourceItem.ProductId, sourceItem.Quantity);
        }
    }

    private BasketItem? FindItem(int productId)
    {
        return _items.Find(item => item.ProductId == productId);
    }

    private static void ValidateProductId(int productId)
    {
        if (productId <= 0)
            throw new ArgumentOutOfRangeException(nameof(productId));
    }
}
