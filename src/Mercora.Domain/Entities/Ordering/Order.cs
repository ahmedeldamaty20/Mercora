using Mercora.Domain.Common;
using Mercora.Domain.Enums.Ordering;
using Mercora.Domain.ValueObjects.Ordering;

namespace Mercora.Domain.Entities.Ordering;

public sealed class Order : BaseEntity
{
    public const string CurrencyCode = "EGP";

    public static TimeSpan ReservationDuration { get; } = TimeSpan.FromMinutes(30);

    private readonly List<OrderItem> _items = [];

    public string BuyerId { get; private set; } = null!;

    public string BuyerEmail { get; private set; } = null!;

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset ReservationExpiresAtUtc { get; private set; }

    public ShippingAddress ShippingAddress { get; private set; } = null!;

    public DeliveryMethodSnapshot DeliveryMethod { get; private set; } = null!;

    public IReadOnlyCollection<OrderItem> Items => _items.AsReadOnly();

    public OrderStatus Status { get; private set; }

    public PaymentStatus PaymentStatus { get; private set; }

    public string Currency => CurrencyCode;

    public decimal SubTotal => _items.Sum(item => item.TotalPrice);

    public decimal Total => SubTotal + DeliveryMethod.Cost;

    private Order() { }

    public Order(string buyerId, string buyerEmail, ShippingAddress shippingAddress,
        DeliveryMethodSnapshot deliveryMethod, IEnumerable<OrderItem> items,  DateTimeOffset createdAtUtc)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(buyerId);
        ArgumentException.ThrowIfNullOrWhiteSpace(buyerEmail);

        ArgumentNullException.ThrowIfNull(shippingAddress);
        ArgumentNullException.ThrowIfNull(deliveryMethod);
        ArgumentNullException.ThrowIfNull(items);

        if (createdAtUtc == default || createdAtUtc.Offset != TimeSpan.Zero)
        {
            throw new ArgumentException("Order creation time must be a valid UTC timestamp.", nameof(createdAtUtc));
        }

        var validatedItems = CreateOrderItems(items);

        BuyerId = buyerId;
        BuyerEmail = buyerEmail.Trim();

        ShippingAddress = shippingAddress;
        DeliveryMethod = deliveryMethod;

        CreatedAtUtc = createdAtUtc;

        ReservationExpiresAtUtc = createdAtUtc.Add(ReservationDuration);

        Status = OrderStatus.Pending;
        PaymentStatus = PaymentStatus.Pending;

        _items.AddRange(validatedItems);

        // Ensure the complete order total is representable.
        _ = Total;
    }

    private static List<OrderItem> CreateOrderItems(IEnumerable<OrderItem> items)
    {
        List<OrderItem> result = [];

        HashSet<int> productIds = [];

        foreach (var item in items)
        {
            ArgumentNullException.ThrowIfNull(item);

            if (!productIds.Add(item.Product.ProductId))
            {
                throw new ArgumentException("An order cannot contain duplicate products.", nameof(items));
            }

            result.Add(new OrderItem(item.Product, item.UnitPrice, item.Quantity));
        }

        if (result.Count == 0)
        {
            throw new ArgumentException("An order must contain at least one item.", nameof(items));
        }

        return result;
    }
}
