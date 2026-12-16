using Mercora.Domain.Common;

namespace Mercora.Domain.Entities.Catalog;

public class ProductReview : BaseEntity
{
    public int ProductId { get; private set; }

    public string UserId { get; private set; } = null!;

    public int Rating { get; private set; }

    public string? Comment { get; private set; }

    public DateTime CreatedAtUtc { get; private set; }

    public DateTime? UpdatedAtUtc { get; private set; }

    private ProductReview() { }

    public ProductReview(int productId, string userId, int rating, string? comment, DateTime createdAtUtc)
    {
        if (productId <= 0)
            throw new ArgumentOutOfRangeException(nameof(productId));

        ArgumentException.ThrowIfNullOrWhiteSpace(userId);

        ValidateRating(rating);

        ValidateComment(comment);

        ValidateUtc(createdAtUtc);

        ProductId = productId;
        UserId = userId;
        Rating = rating;
        Comment = NormalizeComment(comment);
        CreatedAtUtc = createdAtUtc;
    }

    public void Update(int rating, string? comment, DateTime updatedAtUtc)
    {
        ValidateRating(rating);
        ValidateComment(comment);
        ValidateUtc(updatedAtUtc);

        if (updatedAtUtc < (UpdatedAtUtc ?? CreatedAtUtc))
            throw new ArgumentOutOfRangeException(nameof(updatedAtUtc));

        Rating = rating;
        Comment = NormalizeComment(comment);
        UpdatedAtUtc = updatedAtUtc;
    }

    private static void ValidateRating(int rating)
    {
        if (rating is < 1 or > 5)
            throw new ArgumentOutOfRangeException(nameof(rating), "Rating must be between 1 and 5.");
    }

    private static void ValidateComment(string? comment)
    {
        if (comment?.Trim().Length > 2000)
            throw new ArgumentException("Comment cannot exceed 2000 characters.", nameof(comment));
    }

    private static string? NormalizeComment(string? comment)
    {
        return string.IsNullOrWhiteSpace(comment) ? null : comment.Trim();
    }

    private static void ValidateUtc(DateTime dateTime)
    {
        if (dateTime.Kind != DateTimeKind.Utc)
            throw new ArgumentException("Date must be in UTC.", nameof(dateTime));
    }
}
