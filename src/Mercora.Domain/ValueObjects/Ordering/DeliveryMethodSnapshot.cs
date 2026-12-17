using Mercora.Domain.Common;

namespace Mercora.Domain.ValueObjects.Ordering;

public sealed record DeliveryMethodSnapshot
{
    public int DeliveryMethodId { get; }

    public string Name { get; }

    public string Description { get; }

    public decimal Cost { get; }

    public string DeliveryTime { get; }

    public DeliveryMethodSnapshot(int deliveryMethodId, string name, string description, decimal cost, string deliveryTime)
    {
        if (deliveryMethodId <= 0)
            throw new ArgumentOutOfRangeException(nameof(deliveryMethodId));

        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        ArgumentException.ThrowIfNullOrWhiteSpace(description);

        ArgumentException.ThrowIfNullOrWhiteSpace(deliveryTime);

        if (cost < 0)
            throw new ArgumentOutOfRangeException(nameof(cost), "Delivery cost cannot be negative.");

        MoneyPrecision.Validate(cost, nameof(cost));

        DeliveryMethodId = deliveryMethodId;
        Name = name.Trim();
        Description = description.Trim();
        Cost = cost;
        DeliveryTime = deliveryTime.Trim();
    }
}