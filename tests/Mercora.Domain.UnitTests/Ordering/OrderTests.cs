using Mercora.Domain.Entities.Ordering;
using Mercora.Domain.Enums.Ordering;
using Mercora.Domain.ValueObjects.Ordering;

namespace Mercora.Domain.UnitTests.Ordering;
public class OrderTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private static ShippingAddress CreateAddress()
    {
        return new ShippingAddress("Ahmed", "Eldamaty", "01012345678", "Example Street", "Tanta", "Egypt");
    }

    private static DeliveryMethodSnapshot CreateDeliveryMethod(decimal cost = 80m)
    {
        return new DeliveryMethodSnapshot(1, "Standard", "Standard delivery", cost, "3-5 days");
    }

    private static OrderItem CreateItem(int productId = 1, decimal unitPrice = 100m, int quantity = 2)
    {
        var snapshot = new ProductSnapshot(productId, $"Product {productId}", "cover.jpg");

        return new OrderItem(snapshot, unitPrice, quantity);
    }

    private static Order CreateOrder(IEnumerable<OrderItem>? items = null, decimal deliveryCost = 80m)
    {
        return new Order(
            "user-123",
            "buyer@example.com",
            CreateAddress(),
            CreateDeliveryMethod(deliveryCost),
            items ?? [CreateItem()],
            CreatedAt
        );
    }

    [Fact]
    public void Constructor_ValidValues_CreatesOrder()
    {
        var address = CreateAddress();
        var deliveryMethod = CreateDeliveryMethod();
        var item = CreateItem();

        var order = new Order("user-123", "buyer@example.com", address, deliveryMethod, [item], CreatedAt);

        Assert.Equal("user-123", order.BuyerId);
        Assert.Equal("buyer@example.com", order.BuyerEmail);

        Assert.Equal(address, order.ShippingAddress);
        Assert.Equal(deliveryMethod, order.DeliveryMethod);

        Assert.Equal(CreatedAt, order.CreatedAtUtc);
        Assert.Single(order.Items);

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);

        Assert.Equal("EGP", order.Currency);
        Assert.Equal(200m, order.SubTotal);
        Assert.Equal(280m, order.Total);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidBuyerId_ThrowsException(string? buyerId)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Order(
                buyerId!,
                "buyer@example.com",
                CreateAddress(),
                CreateDeliveryMethod(),
                [CreateItem()],
                CreatedAt
            )
        );
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidBuyerEmail_ThrowsException(string? buyerEmail)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Order(
                "user-123",
                buyerEmail!,
                CreateAddress(),
                CreateDeliveryMethod(),
                [CreateItem()],
                CreatedAt
            )
        );
    }

    [Fact]
    public void Constructor_EmailWithWhitespace_TrimsEmail()
    {
        var order = new Order(
            "user-123",
            "  buyer@example.com  ",
            CreateAddress(),
            CreateDeliveryMethod(),
            [CreateItem()],
            CreatedAt
        );

        Assert.Equal("buyer@example.com", order.BuyerEmail);
    }

    [Fact]
    public void Constructor_NullShippingAddress_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Order(
                "user-123",
                "buyer@example.com",
                null!,
                CreateDeliveryMethod(),
                [CreateItem()],
                CreatedAt
            )
        );
    }

    [Fact]
    public void Constructor_NullDeliveryMethod_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Order(
                "user-123",
                "buyer@example.com",
                CreateAddress(),
                null!,
                [CreateItem()],
                CreatedAt
            )
        );
    }

    [Fact]
    public void Constructor_NullItems_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new Order(
                "user-123",
                "buyer@example.com",
                CreateAddress(),
                CreateDeliveryMethod(),
                null!,
                CreatedAt
            )
        );
    }

    [Fact]
    public void Constructor_EmptyItems_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() => CreateOrder(Array.Empty<OrderItem>()));
    }

    [Fact]
    public void Constructor_ContainsNullItem_ThrowsException()
    {
        OrderItem[] items = [CreateItem(), null!];

        Assert.Throws<ArgumentNullException>(() => CreateOrder(items));
    }

    [Fact]
    public void Constructor_DuplicateProducts_ThrowsException()
    {
        OrderItem[] items =
        [
            CreateItem(productId: 1),
            CreateItem(productId: 1)
        ];

        Assert.Throws<ArgumentException>(() => CreateOrder(items));
    }

    [Fact]
    public void Constructor_DistinctProducts_AcceptsAllItems()
    {
        OrderItem[] items =
        [
            CreateItem(productId: 1),
            CreateItem(productId: 2),
            CreateItem(productId: 3)
        ];

        var order = CreateOrder(items);

        Assert.Equal(3, order.Items.Count);
    }

    [Fact]
    public void SubTotal_MultipleItems_CalculatesCorrectAmount()
    {
        OrderItem[] items =
        [
            CreateItem(1, 100m, 2),
            CreateItem(2, 99.99m, 3),
            CreateItem(3, 50m, 1)
        ];

        var order = CreateOrder(items);

        Assert.Equal(549.97m, order.SubTotal);
    }

    [Fact]
    public void Total_WithDeliveryCost_IncludesDeliveryCost()
    {
        var order = CreateOrder(deliveryCost: 80m);

        Assert.Equal(200m, order.SubTotal);
        Assert.Equal(280m, order.Total);
    }

    [Fact]
    public void Total_WithFreeDelivery_EqualsSubTotal()
    {
        var order = CreateOrder(deliveryCost: 0m);

        Assert.Equal(order.SubTotal, order.Total);
    }

    [Fact]
    public void Constructor_SetsReservationExpiryAfter30Minutes()
    {
        var order = CreateOrder();

        Assert.Equal(CreatedAt.AddMinutes(30), order.ReservationExpiresAtUtc);

        Assert.Equal(TimeSpan.FromMinutes(30), order.ReservationExpiresAtUtc - order.CreatedAtUtc);
    }

    [Fact]
    public void Constructor_NonUtcCreationTime_ThrowsException()
    {
        var nonUtcTime = CreatedAt.ToOffset(
            TimeSpan.FromHours(2));

        Assert.Throws<ArgumentException>(() =>
            new Order(
                "user-123",
                "buyer@example.com",
                CreateAddress(),
                CreateDeliveryMethod(),
                [CreateItem()],
                nonUtcTime
            )
        );
    }

    [Fact]
    public void Constructor_DefaultCreationTime_ThrowsException()
    {
        Assert.Throws<ArgumentException>(() =>
            new Order(
                "user-123",
                "buyer@example.com",
                CreateAddress(),
                CreateDeliveryMethod(),
                [CreateItem()],
                default
            )
        );
    }

    [Fact]
    public void Constructor_SourceCollectionChanges_DoNotAffectOrder()
    {
        List<OrderItem> items =
        [
            CreateItem(productId: 1),
            CreateItem(productId: 2)
        ];

        var order = CreateOrder(items);

        items.Clear();
        items.Add(CreateItem(productId: 3));

        Assert.Equal(2, order.Items.Count);
        Assert.Equal(400m, order.SubTotal);

        Assert.DoesNotContain(order.Items, item => item.Product.ProductId == 3);
    }

    [Fact]
    public void Constructor_CreatesIndependentOrderItemInstances()
    {
        var originalItem = CreateItem();

        var order = CreateOrder([originalItem]);

        var storedItem = Assert.Single(order.Items);

        Assert.NotSame(originalItem, storedItem);

        Assert.Equal(originalItem.Product, storedItem.Product);
        Assert.Equal(originalItem.UnitPrice, storedItem.UnitPrice);
        Assert.Equal(originalItem.Quantity, storedItem.Quantity);
    }

    [Fact]
    public void DifferentOrders_DoNotShareChildEntityInstances()
    {
        var item = CreateItem();

        var firstOrder = CreateOrder([item]);

        var secondOrder = CreateOrder([item]);

        Assert.NotSame(firstOrder.Items.Single(), secondOrder.Items.Single());
    }

    [Fact]
    public void Items_CannotBeModifiedExternally()
    {
        var order = CreateOrder();

        var collection = Assert.IsAssignableFrom<ICollection<OrderItem>>(order.Items);

        Assert.True(collection.IsReadOnly);

        Assert.Throws<NotSupportedException>(() => collection.Add(CreateItem(productId: 2)));

        Assert.Throws<NotSupportedException>(() => collection.Clear());

        Assert.Single(order.Items);
    }

    [Fact]
    public void Constructor_SubTotalExceedsDecimalRange_ThrowsException()
    {
        OrderItem[] items =
        [
            CreateItem(1, decimal.MaxValue, 1),
            CreateItem(2, 1m, 1)
        ];

        Assert.Throws<OverflowException>(() => CreateOrder(items, deliveryCost: 0m));
    }

    [Fact]
    public void Constructor_TotalExceedsDecimalRange_ThrowsException()
    {
        OrderItem[] items =
        [
            CreateItem(1, decimal.MaxValue, 1)
        ];

        Assert.Throws<OverflowException>(() => CreateOrder(items, deliveryCost: 1m));
    }
}
