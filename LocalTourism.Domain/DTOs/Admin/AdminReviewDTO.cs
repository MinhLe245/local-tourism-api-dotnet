public class BusinessReviewSummaryDTO
{
    public int BusinessId { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public int TotalServices { get; set; }
    public int TotalReviews { get; set; }
    public double AverageRating { get; set; }
    public int LowRatingCount { get; set; }
    public List<ServiceReviewSummaryDTO> Services { get; set; } = new();
}

public class ServiceReviewSummaryDTO
{
    public int ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int TotalReviews { get; set; }
    public double AverageRating { get; set; }
    public int LowRatingCount { get; set; }
    public List<ReviewItemDTO> Reviews { get; set; } = new();
}

public class ReviewItemDTO
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public byte Rating { get; set; }
    public string? Title { get; set; }
    public string Content { get; set; } = string.Empty;
    public string? ReplyContent { get; set; }
    public bool IsHidden { get; set; }
    public DateTime CreatedAt { get; set; }
}