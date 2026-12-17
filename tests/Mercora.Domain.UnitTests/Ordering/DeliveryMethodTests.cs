using Mercora.Domain.Entities.Ordering;

namespace Mercora.Domain.UnitTests.Ordering;
public class DeliveryMethodTests
{
    private static DeliveryMethod CreateMethod(string name = "Standard", string description = "Standard delivery",
        decimal cost = 50m, string deliveryTime = "3-5 days")
    {
        return new DeliveryMethod(name, description, cost, deliveryTime);
    }

    private sealed class PersistedDeliveryMethod : DeliveryMethod
    {
        public PersistedDeliveryMethod(int id = 1) : base("Standard", "Standard delivery", 50m, "3-5 days")
        {
            Id = id;
        }
    }

    [Fact]
    public void Constructor_ValidValues_CreatesActiveMethod()
    {
        var method = CreateMethod();

        Assert.Equal("Standard", method.Name);
        Assert.Equal("Standard delivery", method.Description);
        Assert.Equal(50m, method.Cost);
        Assert.Equal("3-5 days", method.DeliveryTime);
        Assert.True(method.IsActive);
    }

    [Fact]
    public void Constructor_ZeroCost_AllowsFreeShipping()
    {
        var method = CreateMethod(cost: 0m);

        Assert.Equal(0m, method.Cost);
    }

    [Fact]
    public void Constructor_NegativeCost_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => CreateMethod(cost: -1m));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidName_ThrowsException(string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateMethod(name: name!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidDescription_ThrowsException(string? description)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateMethod(description: description!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidDeliveryTime_ThrowsException(string? deliveryTime)
    {
        Assert.ThrowsAny<ArgumentException>(() => CreateMethod(deliveryTime: deliveryTime!));
    }

    [Fact]
    public void Constructor_WhitespaceValues_TrimsValues()
    {
        var method = CreateMethod(name: " Standard ", description: " Standard delivery ", deliveryTime: " 3-5 days ");

        Assert.Equal("Standard", method.Name);
        Assert.Equal("Standard delivery", method.Description);
        Assert.Equal("3-5 days", method.DeliveryTime);
    }

    [Fact]
    public void Rename_ValidName_UpdatesName()
    {
        var method = CreateMethod();

        method.Rename(" Express ");

        Assert.Equal("Express", method.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_InvalidName_PreservesState(string? name)
    {
        var method = CreateMethod();

        Assert.ThrowsAny<ArgumentException>(() => method.Rename(name!));

        Assert.Equal("Standard", method.Name);
    }

    [Fact]
    public void ChangeDescription_ValidDescription_UpdatesValue()
    {
        var method = CreateMethod();

        method.ChangeDescription(" Updated description ");

        Assert.Equal("Updated description", method.Description);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangeDescription_InvalidDescription_PreservesState(string? description)
    {
        var method = CreateMethod();

        Assert.ThrowsAny<ArgumentException>(() => method.ChangeDescription(description!));

        Assert.Equal("Standard delivery", method.Description);
    }

    [Fact]
    public void ChangeCost_PositiveCost_UpdatesCost()
    {
        var method = CreateMethod();

        method.ChangeCost(100m);

        Assert.Equal(100m, method.Cost);
    }

    [Fact]
    public void ChangeCost_ZeroCost_AllowsFreeShipping()
    {
        var method = CreateMethod();

        method.ChangeCost(0m);

        Assert.Equal(0m, method.Cost);
    }

    [Fact]
    public void ChangeCost_NegativeCost_PreservesState()
    {
        var method = CreateMethod();

        Assert.Throws<ArgumentOutOfRangeException>(() => method.ChangeCost(-0.01m));

        Assert.Equal(50m, method.Cost);
    }

    [Fact]
    public void ChangeDeliveryTime_ValidValue_UpdatesDeliveryTime()
    {
        var method = CreateMethod();

        method.ChangeDeliveryTime(" 1-2 days ");

        Assert.Equal("1-2 days", method.DeliveryTime);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ChangeDeliveryTime_InvalidValue_PreservesState(string? deliveryTime)
    {
        var method = CreateMethod();

        Assert.ThrowsAny<ArgumentException>(() => method.ChangeDeliveryTime(deliveryTime!));

        Assert.Equal("3-5 days", method.DeliveryTime);
    }

    [Fact]
    public void Deactivate_ActiveMethod_MakesMethodInactive()
    {
        var method = CreateMethod();

        method.Deactivate();

        Assert.False(method.IsActive);
    }

    [Fact]
    public void Activate_InactiveMethod_MakesMethodActive()
    {
        var method = CreateMethod();

        method.Deactivate();
        method.Activate();

        Assert.True(method.IsActive);
    }

    [Fact]
    public void Deactivate_RepeatedOperation_IsIdempotent()
    {
        var method = CreateMethod();

        method.Deactivate();
        method.Deactivate();

        Assert.False(method.IsActive);
    }

    [Fact]
    public void Activate_RepeatedOperation_IsIdempotent()
    {
        var method = CreateMethod();

        method.Activate();
        method.Activate();

        Assert.True(method.IsActive);
    }

    [Fact]
    public void ChangeCost_InactiveMethod_UpdatesCost()
    {
        var method = CreateMethod();

        method.Deactivate();
        method.ChangeCost(80m);

        Assert.Equal(80m, method.Cost);
        Assert.False(method.IsActive);
    }

    [Fact]
    public void CreateSnapshot_ActivePersistedMethod_CopiesValues()
    {
        var method = new PersistedDeliveryMethod();

        var snapshot = method.CreateSnapshot();

        Assert.Equal(1, snapshot.DeliveryMethodId);
        Assert.Equal("Standard", snapshot.Name);
        Assert.Equal("Standard delivery", snapshot.Description);
        Assert.Equal(50m, snapshot.Cost);
        Assert.Equal("3-5 days", snapshot.DeliveryTime);
    }

    [Fact]
    public void CreateSnapshot_InactiveMethod_ThrowsException()
    {
        var method = new PersistedDeliveryMethod();

        method.Deactivate();

        Assert.Throws<InvalidOperationException>(() => method.CreateSnapshot());
    }

    [Fact]
    public void CreateSnapshot_UnpersistedMethod_ThrowsException()
    {
        var method = CreateMethod();

        Assert.Equal(0, method.Id);

        Assert.Throws<InvalidOperationException>(() => method.CreateSnapshot());
    }

    [Fact]
    public void CreateSnapshot_ReactivatedMethod_Succeeds()
    {
        var method = new PersistedDeliveryMethod();

        method.Deactivate();
        method.Activate();

        var snapshot = method.CreateSnapshot();

        Assert.Equal(1, snapshot.DeliveryMethodId);
    }

    [Fact]
    public void CreateSnapshot_FreeShipping_CopiesZeroCost()
    {
        var method = new PersistedDeliveryMethod();

        method.ChangeCost(0m);

        var snapshot = method.CreateSnapshot();

        Assert.Equal(0m, snapshot.Cost);
    }

    [Fact]
    public void CreateSnapshot_EntityChanges_PreserveOldSnapshot()
    {
        var method = new PersistedDeliveryMethod();

        var snapshot = method.CreateSnapshot();

        method.Rename("Express");
        method.ChangeDescription("Updated delivery");
        method.ChangeCost(100m);
        method.ChangeDeliveryTime("1-2 days");
        method.Deactivate();

        Assert.Equal(1, snapshot.DeliveryMethodId);
        Assert.Equal("Standard", snapshot.Name);
        Assert.Equal("Standard delivery", snapshot.Description);
        Assert.Equal(50m, snapshot.Cost);
        Assert.Equal("3-5 days", snapshot.DeliveryTime);
    }

    [Fact]
    public void CreateSnapshot_AfterCostChange_CreatesNewSnapshot()
    {
        var method = new PersistedDeliveryMethod();

        var first = method.CreateSnapshot();

        method.ChangeCost(100m);

        var second = method.CreateSnapshot();

        Assert.Equal(50m, first.Cost);
        Assert.Equal(100m, second.Cost);
        Assert.NotEqual(first, second);
    }

    [Fact]
    public void CreateSnapshot_UnchangedMethod_CreatesEqualValues()
    {
        var method = new PersistedDeliveryMethod();

        var first = method.CreateSnapshot();
        var second = method.CreateSnapshot();

        Assert.NotSame(first, second);
        Assert.Equal(first, second);
    }

    [Fact]
    public void ChangeCost_InvalidPrecision_PreservesState()
    {
        var method = CreateMethod();

        var originalCost = method.Cost;

        Assert.Throws<ArgumentOutOfRangeException>(() => method.ChangeCost(50.123m));

        Assert.Equal(originalCost, method.Cost);
    }

    [Fact]
    public void ChangeCost_ValidPrecision_UpdatesCost()
    {
        var method = CreateMethod();

        method.ChangeCost(50.99m);

        Assert.Equal(50.99m, method.Cost);
    }
}