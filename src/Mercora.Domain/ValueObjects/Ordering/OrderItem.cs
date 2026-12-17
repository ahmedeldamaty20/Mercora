using Mercora.Domain.Common;
using Mercora.Domain.ValueObjects.Ordering;

namespace Mercora.Domain.Entities.Ordering;

public class OrderItem : BaseEntity
{
    public ProductSnapshot Product { get; private set; } = null!;

    public decimal UnitPrice { get; private set; }

    public int Quantity { get; private set; }

    public decimal TotalPrice => UnitPrice * Quantity;

    private OrderItem() { }

    public OrderItem(ProductSnapshot product, decimal unitPrice, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (unitPrice <= 0)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price must be greater than zero.");

        if (decimal.Round(unitPrice, 2) != unitPrice)
            throw new ArgumentOutOfRangeException(nameof(unitPrice), "Unit price cannot have more than two decimal places.");

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");

        // Ensure the total is representable before
        // creating the order item.
        _ = unitPrice * quantity;

        Product = product;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}