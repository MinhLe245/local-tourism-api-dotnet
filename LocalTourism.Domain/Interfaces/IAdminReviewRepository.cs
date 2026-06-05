
namespace LocalTourism.Domain.Interfaces
{
    public interface IAdminReviewRepository
    {
        Task<List<BusinessReviewSummaryDTO>> GetBusinessReviewSummaryAsync();
        Task<bool> HideReviewAsync(int reviewId);
        Task<bool> ShowReviewAsync(int reviewId);
    }
}