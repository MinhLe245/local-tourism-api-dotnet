using LocalTourism.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Interfaces
{
    public interface IUnitOfWork
    {
        // khai bao dayyy
        IUserRepository Users { get; }
        ICustomerRepository Customers { get; }
        IBusinessRepository Business { get; }
        IPostRepository Posts { get; }
        IChatRepository Chats { get; }
        IServiceRepository Services { get; }
        IServiceOptionRepository Options { get; }
        ICustomerServiceRepository CustomerService { get; }
        IBookingRepository Bookings { get; }
        IPaymentRepository Payments { get; }

        IServiceManagementRepository ServicesManagements { get; }
        IAdminWalletRepository AdminWallets { get; }
        IServiceReviewRepository Reviews { get; }
        IServiceCategoryRepository ServiceCategories { get; }
        IProfileRepository Profiles { get; }
        IPlaceRepository Placements { get; }
        IBusinessWalletRepository BusinessWallets { get; }
        IBusinessBankRepository BusinessBanks { get; }
        IRevenueStatisticsRepository RevenueStatistics { get; }
        IUserStatisticsRepository UserStatistics { get; }
        IAdminChatRepository AdminChats { get; }
        IAdminBookingRepository AdminBookings { get; }
        IResourceStatisticsRepository ResourceStatistics { get; }
        IPasswordResetTokenRepository PasswordResetToken { get; }


        Task<int> CompleteAsync();
        Task<IDbContextTransaction> BeginTransactionAsync();

    }
}
