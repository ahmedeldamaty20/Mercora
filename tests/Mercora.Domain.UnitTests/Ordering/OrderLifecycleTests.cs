
using Mercora.Domain.Entities.Ordering;
using Mercora.Domain.Enums.Ordering;
using Mercora.Domain.ValueObjects.Ordering;
using Xunit;

namespace Mercora.Domain.UnitTests.Ordering;

public class OrderLifecycleTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 18, 10, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset DuringReservation = CreatedAt.AddMinutes(5);

    private static readonly DateTimeOffset ReservationDeadline = CreatedAt.AddMinutes(30);

    private static Order CreateOrder()
    {
        var address = new ShippingAddress("Ahmed", "Eldamaty", "01012345678", "Example Street", "Tanta", "Egypt");

        var deliveryMethod = new DeliveryMethodSnapshot(1, "Standard", "Standard delivery", 80m, "3-5 days");

        var product = new ProductSnapshot(1, "Product 1", "cover.jpg");

        return new Order("user-123", "buyer@example.com", address, deliveryMethod, [new OrderItem(product, 100m, 2)], CreatedAt);
    }

    private static Order CreatePaidOrder()
    {
        var order = CreateOrder();

        order.RecordPaymentSucceeded(DuringReservation);

        return order;
    }

    private static Order CreateOrderInState(OrderStatus status)
    {
        var order = CreateOrder();

        switch (status)
        {
            case OrderStatus.Pending:
                return order;

            case OrderStatus.Cancelled:
                order.Cancel();
                return order;

            case OrderStatus.Expired:
                order.ExpireReservation(ReservationDeadline);
                return order;

            case OrderStatus.Confirmed:
                order.RecordPaymentSucceeded(DuringReservation);
                return order;

            case OrderStatus.Processing:
                order.RecordPaymentSucceeded(DuringReservation);
                order.StartProcessing();
                return order;

            case OrderStatus.Shipped:
                order.RecordPaymentSucceeded(DuringReservation);
                order.StartProcessing();
                order.Ship();
                return order;

            case OrderStatus.Delivered:
                order.RecordPaymentSucceeded(DuringReservation);
                order.StartProcessing();
                order.Ship();
                order.Deliver();
                return order;

            default:
                throw new ArgumentOutOfRangeException(nameof(status));
        }
    }

    [Fact]
    public void RecordPaymentSucceeded_ActiveReservation_ConfirmsOrder()
    {
        var order = CreateOrder();

        order.RecordPaymentSucceeded(DuringReservation);

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(PaymentStatus.Succeeded, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentSucceeded_JustBeforeDeadline_ConfirmsOrder()
    {
        var order = CreateOrder();

        order.RecordPaymentSucceeded(ReservationDeadline.AddTicks(-1));

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(PaymentStatus.Succeeded, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentFailed_PendingOrder_KeepsOrderPending()
    {
        var order = CreateOrder();

        order.RecordPaymentFailed(DuringReservation);

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Failed, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentFailed_RepeatedFailure_IsIdempotent()
    {
        var order = CreateOrder();

        order.RecordPaymentFailed(DuringReservation);
        order.RecordPaymentFailed(DuringReservation);

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Failed, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentFailed_AtDeadline_ExpiresOrder()
    {
        var order = CreateOrder();

        order.RecordPaymentFailed(ReservationDeadline);

        Assert.Equal(OrderStatus.Expired, order.Status);
        Assert.Equal(PaymentStatus.Failed, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Processing)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered)]
    public void RecordPaymentSucceeded_AlreadyPaid_PreservesState(OrderStatus status)
    {
        var order = CreateOrderInState(status);

        order.RecordPaymentSucceeded(ReservationDeadline.AddMinutes(10));

        Assert.Equal(status, order.Status);
        Assert.Equal(PaymentStatus.Succeeded, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Processing)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered)]
    public void RecordPaymentFailed_AfterSuccess_DoesNotRevertPayment(OrderStatus status)
    {
        var order = CreateOrderInState(status);

        order.RecordPaymentFailed(DuringReservation);

        Assert.Equal(status, order.Status);
        Assert.Equal(PaymentStatus.Succeeded, order.PaymentStatus);
    }

    [Fact]
    public void RetryPayment_FailedPayment_ChangesPaymentToPending()
    {
        var order = CreateOrder();

        order.RecordPaymentFailed(DuringReservation);

        order.RetryPayment(CreatedAt.AddMinutes(10));

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
        Assert.Equal(ReservationDeadline, order.ReservationExpiresAtUtc);
    }

    [Fact]
    public void RetryPayment_WithoutFailure_ThrowsException()
    {
        var order = CreateOrder();

        Assert.Throws<InvalidOperationException>(() => order.RetryPayment(DuringReservation));

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
    }

    [Fact]
    public void RetryPayment_AlreadyPaid_ThrowsException()
    {
        var order = CreatePaidOrder();

        Assert.Throws<InvalidOperationException>(() => order.RetryPayment(DuringReservation));

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(PaymentStatus.Succeeded, order.PaymentStatus);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public void RetryPayment_ReservationDeadlinePassed_ThrowsException(
        int elapsedMinutes)
    {
        var order = CreateOrder();

        order.RecordPaymentFailed(DuringReservation);

        Assert.Throws<InvalidOperationException>(() => order.RetryPayment(CreatedAt.AddMinutes(elapsedMinutes)));

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Failed, order.PaymentStatus);
        Assert.Equal(ReservationDeadline, order.ReservationExpiresAtUtc);
    }

    [Fact]
    public void PaymentSucceeds_AfterRetry_ConfirmsOrder()
    {
        var order = CreateOrder();

        order.RecordPaymentFailed(DuringReservation);

        order.RetryPayment(CreatedAt.AddMinutes(10));

        order.RecordPaymentSucceeded(CreatedAt.AddMinutes(15));

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(PaymentStatus.Succeeded, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentSucceeded_AfterFailure_ConfirmsOrder()
    {
        var order = CreateOrder();

        order.RecordPaymentFailed(DuringReservation);

        order.RecordPaymentSucceeded(CreatedAt.AddMinutes(10));

        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(PaymentStatus.Succeeded, order.PaymentStatus);
    }

    [Fact]
    public void ExpireReservation_BeforeDeadline_DoesNotExpireOrder()
    {
        var order = CreateOrder();

        var changed = order.ExpireReservation(ReservationDeadline.AddTicks(-1));

        Assert.False(changed);
        Assert.Equal(OrderStatus.Pending, order.Status);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public void ExpireReservation_AtOrAfterDeadline_ExpiresOrder(int elapsedMinutes)
    {
        var order = CreateOrder();

        var changed = order.ExpireReservation(CreatedAt.AddMinutes(elapsedMinutes));

        Assert.True(changed);
        Assert.Equal(OrderStatus.Expired, order.Status);
        Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
    }

    [Fact]
    public void ExpireReservation_AlreadyExpired_ReturnsFalse()
    {
        var order = CreateOrder();

        Assert.True(order.ExpireReservation(ReservationDeadline));

        Assert.False(order.ExpireReservation(ReservationDeadline));

        Assert.Equal(OrderStatus.Expired, order.Status);
    }

    [Fact]
    public void ExpireReservation_PaidOrder_DoesNotExpireOrder()
    {
        var order = CreatePaidOrder();

        var changed = order.ExpireReservation(ReservationDeadline.AddMinutes(10));

        Assert.False(changed);
        Assert.Equal(OrderStatus.Confirmed, order.Status);
        Assert.Equal(PaymentStatus.Succeeded, order.PaymentStatus);
    }

    [Theory]
    [InlineData(30)]
    [InlineData(31)]
    public void RecordPaymentSucceeded_AfterDeadline_RequiresRefund(int elapsedMinutes)
    {
        var order = CreateOrder();

        order.RecordPaymentSucceeded(CreatedAt.AddMinutes(elapsedMinutes));

        Assert.Equal(OrderStatus.Expired, order.Status);
        Assert.Equal(PaymentStatus.RefundPending, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentSucceeded_ExpiredOrder_RequiresRefund()
    {
        var order = CreateOrder();

        order.ExpireReservation(ReservationDeadline);

        order.RecordPaymentSucceeded(ReservationDeadline.AddMinutes(1));

        Assert.Equal(OrderStatus.Expired, order.Status);
        Assert.Equal(PaymentStatus.RefundPending, order.PaymentStatus);
    }

    [Fact]
    public void Fulfillment_ValidTransitions_DeliversOrder()
    {
        var order = CreatePaidOrder();

        order.StartProcessing();

        Assert.Equal(OrderStatus.Processing, order.Status);

        order.Ship();

        Assert.Equal(OrderStatus.Shipped, order.Status);

        order.Deliver();

        Assert.Equal(OrderStatus.Delivered, order.Status);
        Assert.Equal(PaymentStatus.Succeeded, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Processing)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Expired)]
    public void StartProcessing_InvalidState_ThrowsException(OrderStatus status)
    {
        var order = CreateOrderInState(status);
        var previousPaymentStatus = order.PaymentStatus;

        Assert.Throws<InvalidOperationException>(() => order.StartProcessing());

        Assert.Equal(status, order.Status);
        Assert.Equal(previousPaymentStatus, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Expired)]
    public void Ship_InvalidState_ThrowsException(OrderStatus status)
    {
        var order = CreateOrderInState(status);
        var previousPaymentStatus = order.PaymentStatus;

        Assert.Throws<InvalidOperationException>(() => order.Ship());

        Assert.Equal(status, order.Status);
        Assert.Equal(previousPaymentStatus, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Processing)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Expired)]
    public void Deliver_InvalidState_ThrowsException(OrderStatus status)
    {
        var order = CreateOrderInState(status);
        var previousPaymentStatus = order.PaymentStatus;

        Assert.Throws<InvalidOperationException>(() => order.Deliver());

        Assert.Equal(status, order.Status);
        Assert.Equal(previousPaymentStatus, order.PaymentStatus);
    }

    [Fact]
    public void Cancel_UnpaidOrder_CancelsWithoutRefund()
    {
        var order = CreateOrder();

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
    }

    [Fact]
    public void Cancel_FailedPayment_CancelsWithoutRefund()
    {
        var order = CreateOrder();

        order.RecordPaymentFailed(DuringReservation);

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.Failed, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Processing)]
    public void Cancel_PaidOrderBeforeShipping_RequiresRefund(OrderStatus status)
    {
        var order = CreateOrderInState(status);

        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.RefundPending, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Expired)]
    public void Cancel_InvalidState_ThrowsException(OrderStatus status)
    {
        var order = CreateOrderInState(status);
        var previousPaymentStatus = order.PaymentStatus;

        Assert.Throws<InvalidOperationException>(() => order.Cancel());

        Assert.Equal(status, order.Status);
        Assert.Equal(previousPaymentStatus, order.PaymentStatus);
    }

    [Fact]
    public void Cancel_AlreadyCancelled_IsIdempotent()
    {
        var order = CreatePaidOrder();

        order.Cancel();
        order.Cancel();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.RefundPending, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentSucceeded_CancelledOrder_RequiresRefund()
    {
        var order = CreateOrder();

        order.Cancel();

        order.RecordPaymentSucceeded(DuringReservation);

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.RefundPending, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Expired)]
    public void RecordRefundSucceeded_PendingRefund_CompletesRefund(OrderStatus status)
    {
        var order = CreateOrderInState(status);

        order.RecordPaymentSucceeded(ReservationDeadline.AddMinutes(1));

        order.RecordRefundSucceeded();

        Assert.Equal(status, order.Status);
        Assert.Equal(PaymentStatus.Refunded, order.PaymentStatus);
    }

    [Fact]
    public void RecordRefundSucceeded_AlreadyRefunded_IsIdempotent()
    {
        var order = CreatePaidOrder();

        order.Cancel();

        order.RecordRefundSucceeded();
        order.RecordRefundSucceeded();

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.Refunded, order.PaymentStatus);
    }

    [Theory]
    [InlineData(OrderStatus.Pending)]
    [InlineData(OrderStatus.Confirmed)]
    [InlineData(OrderStatus.Processing)]
    [InlineData(OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered)]
    [InlineData(OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Expired)]
    public void RecordRefundSucceeded_NoPendingRefund_ThrowsException(OrderStatus status)
    {
        var order = CreateOrderInState(status);
        var previousPaymentStatus = order.PaymentStatus;

        Assert.Throws<InvalidOperationException>(() => order.RecordRefundSucceeded());

        Assert.Equal(status, order.Status);
        Assert.Equal(previousPaymentStatus, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentSucceeded_RefundPending_DoesNotChangeState()
    {
        var order = CreatePaidOrder();

        order.Cancel();

        order.RecordPaymentSucceeded(DuringReservation);

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.RefundPending, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentSucceeded_AlreadyRefunded_DoesNotChangeState()
    {
        var order = CreatePaidOrder();

        order.Cancel();
        order.RecordRefundSucceeded();

        order.RecordPaymentSucceeded(DuringReservation);

        Assert.Equal(OrderStatus.Cancelled, order.Status);
        Assert.Equal(PaymentStatus.Refunded, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentSucceeded_BeforeOrderCreation_ThrowsException()
    {
        var order = CreateOrder();

        Assert.Throws<ArgumentException>(() => order.RecordPaymentSucceeded(CreatedAt.AddSeconds(-1)));

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
    }

    [Fact]
    public void RecordPaymentSucceeded_NonUtcTime_ThrowsException()
    {
        var order = CreateOrder();

        var nonUtcTime = DuringReservation.ToOffset(TimeSpan.FromHours(2));

        Assert.Throws<ArgumentException>(() => order.RecordPaymentSucceeded(nonUtcTime));

        Assert.Equal(OrderStatus.Pending, order.Status);
        Assert.Equal(PaymentStatus.Pending, order.PaymentStatus);
    }
}
