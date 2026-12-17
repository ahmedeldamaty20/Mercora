using Mercora.Domain.ValueObjects.Ordering;

namespace Mercora.Domain.UnitTests.Ordering;
public class DeliveryMethodSnapshotTests
{
    private static DeliveryMethodSnapshot CreateSnapshot(
        int deliveryMethodId = 1,
        string name = "Standard",
        string description = "Standard delivery",
        decimal cost = 50m,
        string deliveryTime = "3-5 days")
    {
        return new DeliveryMethodSnapshot(deliveryMethodId, name, description, cost, deliveryTime);
    }

    [Fact]
    public void Constructor_ValidValues_CreatesSnapshot()
    {
        var snapshot = CreateSnapshot();

        Assert.Equal(1, snapshot.DeliveryMethodId);
        Assert.Equal("Standard", snapshot.Name);
        Assert.Equal("Standard delivery", snapshot.Description);
        Assert.Equal(50m, snapshot.Cost);
        Assert.Equal("3-5 days", snapshot.DeliveryTime);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_InvalidDeliveryMethodId_ThrowsException(int deliveryMethodId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateSnapshot(deliveryMethodId: deliveryMethodId));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidName_ThrowsException(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateSnapshot(name: name!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidDescription_ThrowsException(string? description)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateSnapshot(description: description!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidDeliveryTime_ThrowsException(string? deliveryTime)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateSnapshot(deliveryTime: deliveryTime!));
    }

    [Fact]
    public void Constructor_NegativeCost_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateSnapshot(cost: -0.01m));
    }

    [Fact]
    public void Constructor_ZeroCost_AllowsFreeShipping()
    {
        var snapshot = CreateSnapshot(cost: 0m);

        Assert.Equal(0m, snapshot.Cost);
    }

    [Fact]
    public void Constructor_WhitespaceValues_TrimsValues()
    {
        var snapshot = CreateSnapshot(name: " Standard ", description: " Standard delivery ", deliveryTime: " 3-5 days ");

        Assert.Equal("Standard", snapshot.Name);
        Assert.Equal("Standard delivery", snapshot.Description);
        Assert.Equal("3-5 days", snapshot.DeliveryTime);
    }

    [Fact]
    public void Equality_SameValues_AreEqual()
    {
        var first = CreateSnapshot();
        var second = CreateSnapshot();

        Assert.NotSame(first, second);
        Assert.Equal(first, second);
        Assert.True(first == second);
    }

    [Fact]
    public void Equality_DifferentDeliveryMethodId_AreNotEqual()
    {
        var first = CreateSnapshot();
        var second = CreateSnapshot(deliveryMethodId: 2);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentName_AreNotEqual()
    {
        var first = CreateSnapshot();
        var second = CreateSnapshot(name: "Express");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentDescription_AreNotEqual()
    {
        var first = CreateSnapshot();

        var second = CreateSnapshot(description: "Another description");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentCost_AreNotEqual()
    {
        var first = CreateSnapshot();
        var second = CreateSnapshot(cost: 100m);

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_DifferentDeliveryTime_AreNotEqual()
    {
        var first = CreateSnapshot();

        var second = CreateSnapshot(deliveryTime: "1-2 days");

        Assert.NotEqual(first, second);
    }

    [Fact]
    public void Equality_NormalizedValues_AreEqual()
    {
        var first = CreateSnapshot();

        var second = CreateSnapshot(name: " Standard ", description: " Standard delivery ", deliveryTime: " 3-5 days ");

        Assert.Equal(first, second);
    }

    [Fact]
    public void GetHashCode_EqualSnapshots_ReturnsEqualHashCodes()
    {
        var first = CreateSnapshot();
        var second = CreateSnapshot();

        Assert.Equal(first.GetHashCode(), second.GetHashCode());
    }

    [Fact]
    public void Constructor_InvalidCostPrecision_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateSnapshot(cost: 50.123m));
    }

    [Fact]
    public void Constructor_ValidCostPrecision_PreservesCost()
    {
        var snapshot = CreateSnapshot(cost: 50.99m);

        Assert.Equal(50.99m, snapshot.Cost);
    }
}