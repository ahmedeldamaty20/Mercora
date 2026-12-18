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

    private void ValidateOperationTime(DateTimeOffset nowUtc)
    {
        if (nowUtc.Offset != TimeSpan.Zero || nowUtc < CreatedAtUtc)
        {
            throw new ArgumentException("Operation time must be UTC and cannot precede order creation.", nameof(nowUtc));
        }
    }

    public bool ExpireReservation(DateTimeOffset nowUtc)
    {
        ValidateOperationTime(nowUtc);

        if (Status != OrderStatus.Pending)
            return false;

        if (nowUtc < ReservationExpiresAtUtc)
            return false;

        Status = OrderStatus.Expired;

        return true;
    }

    public void RecordPaymentFailed(DateTimeOffset nowUtc)
    {
        ValidateOperationTime(nowUtc);

        if (Status != OrderStatus.Pending)
            return;

        PaymentStatus = PaymentStatus.Failed;

        ExpireReservation(nowUtc);
    }

    public void RetryPayment(DateTimeOffset nowUtc)
    {
        ValidateOperationTime(nowUtc);

        if (Status != OrderStatus.Pending)
        {
            throw new InvalidOperationException("Only pending orders can retry payment.");
        }

        if (PaymentStatus != PaymentStatus.Failed)
        {
            throw new InvalidOperationException("Payment must have failed before retrying.");
        }

        if (nowUtc >= ReservationExpiresAtUtc)
        {
            throw new InvalidOperationException("The inventory reservation has expired.");
        }

        PaymentStatus = PaymentStatus.Pending;
    }

    public void RecordPaymentSucceeded(DateTimeOffset nowUtc)
    {
        ValidateOperationTime(nowUtc);

        // Ignore an already processed payment success.
        if (PaymentStatus is PaymentStatus.Succeeded or PaymentStatus.RefundPending or PaymentStatus.Refunded)
        {
            return;
        }

        // An unpaid pending order may have expired.
        ExpireReservation(nowUtc);

        // A payment succeeded for an inactive order.
        if (Status is OrderStatus.Cancelled or OrderStatus.Expired)
        {
            PaymentStatus = PaymentStatus.RefundPending;
            return;
        }

        if (Status != OrderStatus.Pending)
        {
            throw new InvalidOperationException("Payment cannot be confirmed for this order.");
        }

        PaymentStatus = PaymentStatus.Succeeded;
        Status = OrderStatus.Confirmed;
    }

    public void StartProcessing()
    {
        if (Status != OrderStatus.Confirmed || PaymentStatus != PaymentStatus.Succeeded)
        {
            throw new InvalidOperationException("Only confirmed and paid orders can be processed.");
        }

        Status = OrderStatus.Processing;
    }

    public void Ship()
    {
        if (Status != OrderStatus.Processing || PaymentStatus != PaymentStatus.Succeeded)
        {
            throw new InvalidOperationException("Only processing and paid orders can be shipped.");
        }

        Status = OrderStatus.Shipped;
    }

    public void Deliver()
    {
        if (Status != OrderStatus.Shipped || PaymentStatus != PaymentStatus.Succeeded)
        {
            throw new InvalidOperationException("Only shipped and paid orders can be delivered.");
        }

        Status = OrderStatus.Delivered;
    }

    public void Cancel()
    {
        if (Status == OrderStatus.Cancelled)
            return;

        if (Status is not (OrderStatus.Pending or OrderStatus.Confirmed or OrderStatus.Processing))
        {
            throw new InvalidOperationException("The order cannot be cancelled in its current state.");
        }

        if (PaymentStatus == PaymentStatus.Succeeded)
        {
            PaymentStatus = PaymentStatus.RefundPending;
        }

        Status = OrderStatus.Cancelled;
    }

    public void RecordRefundSucceeded()
    {
        if (PaymentStatus == PaymentStatus.Refunded)
            return;

        if (Status is not (OrderStatus.Cancelled or OrderStatus.Expired) || PaymentStatus != PaymentStatus.RefundPending)
        {
            throw new InvalidOperationException("The order does not have a pending refund.");
        }

        PaymentStatus = PaymentStatus.Refunded;
    }
}
