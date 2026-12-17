using Mercora.Domain.Entities.Basket;
using ShoppingBasket = Mercora.Domain.Entities.Basket.Basket;

namespace Mercora.Domain.UnitTests.Basket;
public class BasketTests
{
    private static ShoppingBasket CreateBasket()
    {
        return new ShoppingBasket("basket-123");
    }

    [Fact]
    public void Constructor_ValidId_CreatesEmptyBasket()
    {
        // Arrange
        const string basketId = "basket-123";

        // Act
        var basket = new ShoppingBasket(basketId);

        // Assert
        Assert.Equal(basketId, basket.Id);
        Assert.Empty(basket.Items);
        Assert.True(basket.IsEmpty);
        Assert.Equal(0L, basket.GetTotalQuantity());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_InvalidId_ThrowsException(string? id)
    {
        Assert.ThrowsAny<ArgumentException>(() => new ShoppingBasket(id!));
    }

    [Fact]
    public void AddItem_NewProduct_AddsItem()
    {
        // Arrange
        var basket = CreateBasket();

        // Act
        basket.AddItem(1, 2);

        // Assert
        var item = Assert.Single(basket.Items);

        Assert.Equal(1, item.ProductId);
        Assert.Equal(2, item.Quantity);
        Assert.False(basket.IsEmpty);
        Assert.Equal(2L, basket.GetTotalQuantity());
    }

    [Fact]
    public void AddItem_DuplicateProduct_IncreasesQuantity()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);
        basket.AddItem(1, 3);

        var item = Assert.Single(basket.Items);

        Assert.Equal(1, item.ProductId);
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void AddItem_DifferentProducts_AddsSeparateItems()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);
        basket.AddItem(2, 3);

        Assert.Equal(2, basket.Items.Count);

        Assert.Contains(basket.Items, item => item.ProductId == 1 && item.Quantity == 2);

        Assert.Contains(basket.Items, item => item.ProductId == 2 && item.Quantity == 3);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_InvalidProductId_ThrowsException(int productId)
    {
        var basket = CreateBasket();

        Assert.Throws<ArgumentOutOfRangeException>(() => basket.AddItem(productId, 1));

        Assert.Empty(basket.Items);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void AddItem_InvalidQuantity_ThrowsException(int quantity)
    {
        var basket = CreateBasket();

        Assert.Throws<ArgumentOutOfRangeException>(() => basket.AddItem(1, quantity));

        Assert.Empty(basket.Items);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void AddItem_InvalidQuantityForExistingProduct_PreservesState(int quantity)
    {
        var basket = CreateBasket();

        basket.AddItem(1, 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => basket.AddItem(1, quantity));

        var item = Assert.Single(basket.Items);

        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void AddItem_MaximumQuantity_Succeeds()
    {
        var basket = CreateBasket();

        basket.AddItem(1, int.MaxValue);

        var item = Assert.Single(basket.Items);

        Assert.Equal(int.MaxValue, item.Quantity);
    }

    [Fact]
    public void AddItem_QuantityOverflow_ThrowsAndPreservesState()
    {
        var basket = CreateBasket();

        basket.AddItem(1, int.MaxValue);

        Assert.Throws<OverflowException>(() => basket.AddItem(1, 1));

        var item = Assert.Single(basket.Items);

        Assert.Equal(int.MaxValue, item.Quantity);
    }

    [Fact]
    public void UpdateQuantity_ExistingProduct_ReplacesQuantity()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 5);

        basket.UpdateQuantity(1, 3);

        var item = Assert.Single(basket.Items);

        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    public void UpdateQuantity_Zero_RemovesProduct()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 5);

        basket.UpdateQuantity(1, 0);

        Assert.Empty(basket.Items);
        Assert.True(basket.IsEmpty);
        Assert.Equal(0L, basket.GetTotalQuantity());
    }

    [Fact]
    public void UpdateQuantity_Zero_RemovesOnlyTargetProduct()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 5);
        basket.AddItem(2, 3);

        basket.UpdateQuantity(1, 0);

        var item = Assert.Single(basket.Items);

        Assert.Equal(2, item.ProductId);
        Assert.Equal(3, item.Quantity);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void UpdateQuantity_NegativeQuantity_ThrowsAndPreservesState(int quantity)
    {
        var basket = CreateBasket();

        basket.AddItem(1, 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => basket.UpdateQuantity(1, quantity));

        Assert.Equal(5, Assert.Single(basket.Items).Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void UpdateQuantity_InvalidProductId_ThrowsException(int productId)
    {
        var basket = CreateBasket();

        basket.AddItem(1, 5);

        Assert.Throws<ArgumentOutOfRangeException>(() => basket.UpdateQuantity(productId, 3));

        Assert.Equal(5, Assert.Single(basket.Items).Quantity);
    }

    [Fact]
    public void UpdateQuantity_MissingProduct_ThrowsException()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 5);

        Assert.Throws<InvalidOperationException>(() => basket.UpdateQuantity(2, 3));

        var item = Assert.Single(basket.Items);

        Assert.Equal(1, item.ProductId);
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void UpdateQuantity_MissingProductWithZero_DoesNothing()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 5);

        basket.UpdateQuantity(2, 0);

        var item = Assert.Single(basket.Items);

        Assert.Equal(1, item.ProductId);
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void UpdateQuantity_MaximumQuantity_Succeeds()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 1);

        basket.UpdateQuantity(1, int.MaxValue);

        Assert.Equal(int.MaxValue, Assert.Single(basket.Items).Quantity);
    }

    [Fact]
    public void UpdateQuantity_RepeatedOperation_IsIdempotent()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 5);

        basket.UpdateQuantity(1, 3);
        basket.UpdateQuantity(1, 3);
        basket.UpdateQuantity(1, 3);

        Assert.Equal(3, Assert.Single(basket.Items).Quantity);
    }

    [Fact]
    public void RemoveItem_ExistingProduct_RemovesItem()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);
        basket.AddItem(2, 3);

        basket.RemoveItem(1);

        var item = Assert.Single(basket.Items);

        Assert.Equal(2, item.ProductId);
        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    public void RemoveItem_LastProduct_MakesBasketEmpty()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);

        basket.RemoveItem(1);

        Assert.True(basket.IsEmpty);
        Assert.Empty(basket.Items);
        Assert.Equal(0L, basket.GetTotalQuantity());
    }

    [Fact]
    public void RemoveItem_MissingProduct_DoesNothing()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);

        basket.RemoveItem(999);

        var item = Assert.Single(basket.Items);

        Assert.Equal(1, item.ProductId);
        Assert.Equal(2, item.Quantity);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RemoveItem_InvalidProductId_ThrowsAndPreservesState(int productId)
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);

        Assert.Throws<ArgumentOutOfRangeException>(() => basket.RemoveItem(productId));

        Assert.Equal(2, Assert.Single(basket.Items).Quantity);
    }

    [Fact]
    public void RemoveItem_RepeatedOperation_IsIdempotent()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);
        basket.AddItem(2, 3);

        basket.RemoveItem(1);
        basket.RemoveItem(1);
        basket.RemoveItem(1);

        var item = Assert.Single(basket.Items);

        Assert.Equal(2, item.ProductId);
        Assert.Equal(3, item.Quantity);
    }

    [Fact]
    public void Clear_NonEmptyBasket_RemovesAllItems()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);
        basket.AddItem(2, 3);
        basket.AddItem(3, 4);

        basket.Clear();

        Assert.Empty(basket.Items);
        Assert.True(basket.IsEmpty);
        Assert.Equal(0L, basket.GetTotalQuantity());
    }

    [Fact]
    public void Clear_EmptyBasket_DoesNothing()
    {
        var basket = CreateBasket();

        basket.Clear();

        Assert.Empty(basket.Items);
        Assert.True(basket.IsEmpty);
    }

    [Fact]
    public void Clear_RepeatedOperation_IsIdempotent()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);

        basket.Clear();
        basket.Clear();
        basket.Clear();

        Assert.Empty(basket.Items);
        Assert.True(basket.IsEmpty);
    }

    [Fact]
    public void Clear_ThenAddItem_AllowsBasketReuse()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);

        basket.Clear();

        basket.AddItem(2, 5);

        var item = Assert.Single(basket.Items);

        Assert.Equal(2, item.ProductId);
        Assert.Equal(5, item.Quantity);
        Assert.False(basket.IsEmpty);
        Assert.Equal("basket-123", basket.Id);
    }

    [Fact]
    public void GetTotalQuantity_EmptyBasket_ReturnsZero()
    {
        var basket = CreateBasket();

        Assert.Equal(0L, basket.GetTotalQuantity());
    }

    [Fact]
    public void GetTotalQuantity_MultipleProducts_ReturnsSum()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 3);
        basket.AddItem(2, 5);
        basket.AddItem(3, 2);

        Assert.Equal(3, basket.Items.Count);
        Assert.Equal(10L, basket.GetTotalQuantity());
    }

    [Fact]
    public void GetTotalQuantity_AfterMutations_ReturnsUpdatedSum()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 3);
        basket.AddItem(2, 5);

        Assert.Equal(8L, basket.GetTotalQuantity());

        basket.UpdateQuantity(1, 2);

        Assert.Equal(7L, basket.GetTotalQuantity());

        basket.RemoveItem(2);

        Assert.Equal(2L, basket.GetTotalQuantity());

        basket.Clear();

        Assert.Equal(0L, basket.GetTotalQuantity());
    }

    [Fact]
    public void GetTotalQuantity_ExceedsIntRange_ReturnsCorrectLong()
    {
        var basket = CreateBasket();

        basket.AddItem(1, int.MaxValue);
        basket.AddItem(2, int.MaxValue);

        Assert.Equal(4_294_967_294L, basket.GetTotalQuantity());
    }

    [Fact]
    public void MergeFrom_EmptyTarget_CopiesAllSourceProducts()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        source.AddItem(1, 2);
        source.AddItem(2, 3);

        target.MergeFrom(source);

        Assert.Equal(2, target.Items.Count);

        Assert.Contains(target.Items, item => item.ProductId == 1 && item.Quantity == 2);

        Assert.Contains(target.Items, item => item.ProductId == 2 && item.Quantity == 3);

        Assert.Equal(5L, target.GetTotalQuantity());
        Assert.Equal("user-123", target.Id);
    }

    [Fact]
    public void MergeFrom_EmptySource_PreservesTarget()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        target.AddItem(1, 5);

        target.MergeFrom(source);

        var item = Assert.Single(target.Items);

        Assert.Equal(1, item.ProductId);
        Assert.Equal(5, item.Quantity);
    }

    [Fact]
    public void MergeFrom_BothBasketsEmpty_RemainsEmpty()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        target.MergeFrom(source);

        Assert.Empty(target.Items);
        Assert.True(target.IsEmpty);
    }

    [Fact]
    public void MergeFrom_DifferentProducts_CombinesItems()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        target.AddItem(1, 2);
        source.AddItem(2, 3);

        target.MergeFrom(source);

        Assert.Equal(2, target.Items.Count);

        Assert.Contains(target.Items, item => item.ProductId == 1 && item.Quantity == 2);

        Assert.Contains(target.Items, item => item.ProductId == 2 && item.Quantity == 3);
    }

    [Fact]
    public void MergeFrom_OverlappingProducts_CombinesQuantities()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        target.AddItem(1, 2);
        target.AddItem(2, 1);

        source.AddItem(1, 3);
        source.AddItem(3, 4);

        target.MergeFrom(source);

        Assert.Equal(3, target.Items.Count);

        Assert.Contains(target.Items, item => item.ProductId == 1 && item.Quantity == 5);

        Assert.Contains(target.Items, item => item.ProductId == 2 && item.Quantity == 1);

        Assert.Contains(target.Items, item => item.ProductId == 3 && item.Quantity == 4);

        Assert.Equal(10L, target.GetTotalQuantity());
    }

    [Fact]
    public void MergeFrom_CombinedQuantityEqualsIntMaxValue_Succeeds()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        target.AddItem(1, int.MaxValue - 1);
        source.AddItem(1, 1);

        target.MergeFrom(source);

        Assert.Equal(int.MaxValue, Assert.Single(target.Items).Quantity);
    }

    [Fact]
    public void MergeFrom_NullSource_ThrowsAndPreservesState()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);

        Assert.Throws<ArgumentNullException>(() => basket.MergeFrom(null!));

        Assert.Equal(2, Assert.Single(basket.Items).Quantity);
    }

    [Fact]
    public void MergeFrom_SameInstance_ThrowsAndPreservesState()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);

        Assert.Throws<InvalidOperationException>(() => basket.MergeFrom(basket));

        Assert.Equal(2, Assert.Single(basket.Items).Quantity);
    }

    [Fact]
    public void MergeFrom_DifferentInstancesWithSameId_ThrowsException()
    {
        var target = new ShoppingBasket("basket-123");
        var source = new ShoppingBasket("basket-123");

        target.AddItem(1, 2);
        source.AddItem(1, 3);

        Assert.Throws<InvalidOperationException>(() => target.MergeFrom(source));

        Assert.Equal(2, Assert.Single(target.Items).Quantity);
        Assert.Equal(3, Assert.Single(source.Items).Quantity);
    }

    [Fact]
    public void MergeFrom_QuantityOverflow_PreservesEntireTargetState()
    {
        // Arrange
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        target.AddItem(1, 2);
        target.AddItem(2, int.MaxValue);

        source.AddItem(1, 3);
        source.AddItem(3, 4);
        source.AddItem(2, 1);

        // Act
        Assert.Throws<OverflowException>(() => target.MergeFrom(source));

        // Assert
        Assert.Equal(2, target.Items.Count);

        Assert.Contains(target.Items, item => item.ProductId == 1 && item.Quantity == 2);

        Assert.Contains(target.Items, item => item.ProductId == 2 && item.Quantity == int.MaxValue);

        Assert.DoesNotContain(target.Items, item => item.ProductId == 3);
    }

    [Fact]
    public void MergeFrom_QuantityOverflow_PreservesSourceState()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        target.AddItem(1, int.MaxValue);

        source.AddItem(1, 1);
        source.AddItem(2, 3);

        Assert.Throws<OverflowException>(() => target.MergeFrom(source));

        Assert.Equal(2, source.Items.Count);

        Assert.Contains(source.Items, item => item.ProductId == 1 && item.Quantity == 1);

        Assert.Contains(source.Items, item => item.ProductId == 2 && item.Quantity == 3);
    }

    [Fact]
    public void MergeFrom_SuccessfulMerge_DoesNotModifySource()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        target.AddItem(1, 2);

        source.AddItem(1, 3);
        source.AddItem(2, 4);

        target.MergeFrom(source);

        Assert.Equal(2, source.Items.Count);

        Assert.Contains(source.Items, item => item.ProductId == 1 && item.Quantity == 3);

        Assert.Contains(source.Items, item => item.ProductId == 2 && item.Quantity == 4);

        Assert.Equal("guest-123", source.Id);
    }

    [Fact]
    public void MergeFrom_ModifyingTargetAfterMerge_DoesNotModifySource()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        source.AddItem(1, 3);

        target.MergeFrom(source);

        target.UpdateQuantity(1, 10);

        Assert.Equal(10, Assert.Single(target.Items).Quantity);
        Assert.Equal(3, Assert.Single(source.Items).Quantity);
    }

    [Fact]
    public void MergeFrom_ModifyingSourceAfterMerge_DoesNotModifyTarget()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        source.AddItem(1, 3);

        target.MergeFrom(source);

        source.UpdateQuantity(1, 10);

        Assert.Equal(3, Assert.Single(target.Items).Quantity);
        Assert.Equal(10, Assert.Single(source.Items).Quantity);
    }

    [Fact]
    public void MergeFrom_RepeatedOperation_AddsQuantitiesAgain()
    {
        var target = new ShoppingBasket("user-123");
        var source = new ShoppingBasket("guest-123");

        target.AddItem(1, 2);
        source.AddItem(1, 3);

        target.MergeFrom(source);
        target.MergeFrom(source);

        Assert.Equal(8, Assert.Single(target.Items).Quantity);
        Assert.Equal(3, Assert.Single(source.Items).Quantity);
    }

    [Fact]
    public void Items_ExternalClearAttempt_DoesNotModifyBasket()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);

        if (basket.Items is ICollection<BasketItem> collection)
        {
            Assert.Throws<NotSupportedException>(() => collection.Clear());
        }

        var item = Assert.Single(basket.Items);

        Assert.Equal(1, item.ProductId);
        Assert.Equal(2, item.Quantity);
    }

    [Fact]
    public void Items_ExternalRemoveAttempt_DoesNotModifyBasket()
    {
        var basket = CreateBasket();

        basket.AddItem(1, 2);

        var item = Assert.Single(basket.Items);

        if (basket.Items is ICollection<BasketItem> collection)
        {
            Assert.Throws<NotSupportedException>(() => collection.Remove(item));
        }

        Assert.Single(basket.Items);
        Assert.Equal(2, Assert.Single(basket.Items).Quantity);
    }
}