using Mercora.Domain.Entities.Catalog;

namespace Mercora.Domain.UnitTests.Catalog;
public class ProductReviewTests
{
    private static readonly DateTime CreatedAt = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    private static ProductReview CreateReview()
    {
        return new ProductReview(
            productId: 1,
            userId: "user-123",
            rating: 5,
            comment: "Excellent product",
            createdAtUtc: CreatedAt
        );
    }

    [Fact]
    public void Constructor_WithValidData_ShouldCreateReview()
    {
        var review = CreateReview();

        Assert.Equal(1, review.ProductId);
        Assert.Equal("user-123", review.UserId);
        Assert.Equal(5, review.Rating);
        Assert.Equal("Excellent product", review.Comment);
        Assert.Equal(CreatedAt, review.CreatedAtUtc);
        Assert.Null(review.UpdatedAtUtc);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithInvalidProductId_ShouldThrow(int productId)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProductReview(productId, "user-123", 5, null, CreatedAt));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithInvalidUserId_ShouldThrow(string? userId)
    {
        Assert.ThrowsAny<ArgumentException>(() => new ProductReview(1, userId!, 5, null, CreatedAt));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(3)]
    [InlineData(5)]
    public void Constructor_WithValidRating_ShouldCreateReview(int rating)
    {
        var review = new ProductReview(1, "user-123", rating, null, CreatedAt);

        Assert.Equal(rating, review.Rating);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(6)]
    public void Constructor_WithInvalidRating_ShouldThrow(int rating)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ProductReview(1, "user-123", rating, null, CreatedAt));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithEmptyComment_ShouldNormalizeToNull(string? comment)
    {
        var review = new ProductReview(1, "user-123", 5, comment, CreatedAt);

        Assert.Null(review.Comment);
    }

    [Fact]
    public void Constructor_WithCommentWhitespace_ShouldTrimComment()
    {
        var review = new ProductReview(
            1,
            "user-123",
            5,
            "  Excellent product  ",
            CreatedAt
        );

        Assert.Equal("Excellent product", review.Comment);
    }

    [Fact]
    public void Constructor_WithMaximumCommentLength_ShouldCreateReview()
    {
        var comment = new string('a', 2000);

        var review = new ProductReview(1, "user-123", 5, comment, CreatedAt);

        Assert.Equal(2000, review.Comment!.Length);
    }

    [Fact]
    public void Constructor_WithCommentExceedingLimit_ShouldThrow()
    {
        var comment = new string('a', 2001);

        Assert.Throws<ArgumentException>(() => new ProductReview(1, "user-123", 5, comment, CreatedAt));
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Constructor_WithNonUtcDate_ShouldThrow(DateTimeKind kind)
    {
        var date = DateTime.SpecifyKind(CreatedAt, kind);

        Assert.Throws<ArgumentException>(() => new ProductReview(1, "user-123", 5, null, date));
    }

    [Fact]
    public void Update_WithValidData_ShouldUpdateReview()
    {
        var review = CreateReview();
        var updatedAt = CreatedAt.AddDays(1);

        review.Update(4, "  Good product  ", updatedAt);

        Assert.Equal(4, review.Rating);
        Assert.Equal("Good product", review.Comment);
        Assert.Equal(updatedAt, review.UpdatedAtUtc);

        Assert.Equal(CreatedAt, review.CreatedAtUtc);
        Assert.Equal(1, review.ProductId);
        Assert.Equal("user-123", review.UserId);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void Update_WithInvalidRating_ShouldPreserveState(int rating)
    {
        var review = CreateReview();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            review.Update(
                rating,
                "New comment",
                CreatedAt.AddDays(1)
            )
        );

        Assert.Equal(5, review.Rating);
        Assert.Equal("Excellent product", review.Comment);
        Assert.Null(review.UpdatedAtUtc);
    }

    [Fact]
    public void Update_WithInvalidComment_ShouldPreserveState()
    {
        var review = CreateReview();
        var invalidComment = new string('a', 2001);

        Assert.Throws<ArgumentException>(() =>
            review.Update(
                3,
                invalidComment,
                CreatedAt.AddDays(1)
            )
        );

        Assert.Equal(5, review.Rating);
        Assert.Equal("Excellent product", review.Comment);
        Assert.Null(review.UpdatedAtUtc);
    }

    [Fact]
    public void Update_WithDateBeforeCreation_ShouldThrow()
    {
        var review = CreateReview();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            review.Update(
                4,
                "Updated comment",
                CreatedAt.AddSeconds(-1)
            )
        );

        Assert.Equal(5, review.Rating);
        Assert.Null(review.UpdatedAtUtc);
    }

    [Fact]
    public void Update_WithDateBeforePreviousUpdate_ShouldPreserveState()
    {
        var review = CreateReview();
        var firstUpdate = CreatedAt.AddDays(2);

        review.Update(4, "First update", firstUpdate);

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            review.Update(
                3,
                "Second update",
                CreatedAt.AddDays(1)
            )
        );

        Assert.Equal(4, review.Rating);
        Assert.Equal("First update", review.Comment);
        Assert.Equal(firstUpdate, review.UpdatedAtUtc);
    }

    [Fact]
    public void Update_WithEmptyComment_ShouldRemoveComment()
    {
        var review = CreateReview();

        review.Update(4, "   ", CreatedAt.AddDays(1));

        Assert.Null(review.Comment);
    }

    [Theory]
    [InlineData(DateTimeKind.Local)]
    [InlineData(DateTimeKind.Unspecified)]
    public void Update_WithNonUtcDate_ShouldPreserveState(DateTimeKind kind)
    {
        var review = CreateReview();

        var date = DateTime.SpecifyKind(CreatedAt.AddDays(1), kind);

        Assert.Throws<ArgumentException>(() => review.Update(4, "Updated comment", date));

        Assert.Equal(5, review.Rating);
        Assert.Equal("Excellent product", review.Comment);
        Assert.Null(review.UpdatedAtUtc);
    }

    [Fact]
    public void Update_WithSameTimestamp_ShouldSucceed()
    {
        var review = CreateReview();

        review.Update(4, "Updated comment", CreatedAt);

        Assert.Equal(4, review.Rating);
        Assert.Equal(CreatedAt, review.UpdatedAtUtc);
    }
}
