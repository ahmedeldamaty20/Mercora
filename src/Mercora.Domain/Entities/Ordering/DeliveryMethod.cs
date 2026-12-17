using Mercora.Domain.Common;
using Mercora.Domain.ValueObjects.Ordering;

namespace Mercora.Domain.Entities.Ordering;

public class DeliveryMethod : BaseEntity
{
    public string Name { get; private set; } = null!;

    public string Description { get; private set; } = null!;

    public decimal Cost { get; private set; }

    public string DeliveryTime { get; private set; } = null!;

    public bool IsActive { get; private set; } = true;

    private DeliveryMethod() { }

    public DeliveryMethod(string name, string description, decimal cost, string deliveryTime)
    {
        Rename(name);
        ChangeDescription(description);
        ChangeCost(cost);
        ChangeDeliveryTime(deliveryTime);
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

    public void ChangeCost(decimal cost)
    {
        if (cost < 0)
            throw new ArgumentOutOfRangeException(nameof(cost), "Delivery cost cannot be negative.");

        MoneyPrecision.Validate(cost, nameof(cost));

        Cost = cost;
    }

    public void ChangeDeliveryTime(string deliveryTime)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(deliveryTime);

        DeliveryTime = deliveryTime.Trim();
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

    public DeliveryMethodSnapshot CreateSnapshot()
    {
        if (!IsActive)
            throw new InvalidOperationException("Cannot use an inactive delivery method.");

        if (Id <= 0)
            throw new InvalidOperationException("Delivery method must have a valid identity.");

        return new DeliveryMethodSnapshot(Id, Name, Description, Cost, DeliveryTime);
    }
}