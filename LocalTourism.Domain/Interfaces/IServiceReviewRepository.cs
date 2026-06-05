using LocalTourism.Domain.DTOs.ReviewService;
using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Interfaces
{
    public interface IServiceReviewRepository
    {
        Task<ReviewBookingInfoDTO?> GetBookingDetailForReviewAsync(int detailId, int userId);
        Task<double> GetAverageRatingByServiceAsync(int serviceId);
        Task<bool> CanUserReviewAsync(int detailId, int userId);

        Task<double> GetAverageRatingByBusinessAsync(int businessId);
        Task<List<ServiceReview>> GetReviewHistoryByCustomerAsync(int userId);
        Task<bool> CreateReviewAsync(ServiceReview review);
        Task<BookingDetail?> GetBookingDetailEntityAsync(int detailId, int userId);
        Task<List<ServiceReview>> GetPublicReviewsByServiceAsync(int serviceId);
        Task<List<ServiceReview>> GetReviewsByBusinessOwnerAsync(int userId);



    }
}
