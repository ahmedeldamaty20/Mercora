namespace Mercora.Domain.Entities.Basket;

public sealed class BasketItem
{
    public int ProductId { get; }

    public int Quantity { get; private set; }

    internal BasketItem(int productId, int quantity)
    {
        if (productId <= 0)
            throw new ArgumentOutOfRangeException(nameof(productId));

        ProductId = productId;

        ChangeQuantity(quantity);
    }

    internal void ChangeQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Basket item quantity must be greater than zero.");

        Quantity = quantity;
    }

    internal void IncreaseQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity));

        ChangeQuantity(checked(Quantity + quantity));
    }
}
