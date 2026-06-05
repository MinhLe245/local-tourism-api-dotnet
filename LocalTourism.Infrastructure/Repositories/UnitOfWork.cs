using Application.Interfaces;
using Infrastructure.Services;
using LocalTourism.Application.Interfaces;
using LocalTourism.Application.Interfaces.Repositories;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore.Storage;
using NETCore.MailKit.Core;

namespace LocalTourism.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context; 
        private readonly IMailService _mailService;


        public IUserRepository Users { get; private set; }
        public ICustomerRepository Customers { get; private set; }
        public IBusinessRepository Business { get; private set; }
        public IPostRepository Posts { get; private set; }
        public IChatRepository Chats { get; private set; }
        public IServiceRepository Services { get; private set; }
        public IServiceOptionRepository Options { get; private set; }
        public ICustomerServiceRepository CustomerService { get; private set; }
        public IBookingRepository Bookings { get; private set; }
        public IPaymentRepository Payments { get; private set; }
        public IServiceManagementRepository ServicesManagements { get; private set; }
        public IAdminWalletRepository AdminWallets { get; private set; }
        public IServiceReviewRepository Reviews { get; private set; }
        public IServiceCategoryRepository ServiceCategories { get; private set; }

        public IProfileRepository Profiles { get; private set; }
        public IPlaceRepository Placements { get; private set; }

        public IBusinessWalletRepository BusinessWallets { get; private set; }
        public IBusinessBankRepository BusinessBanks { get; private set; }
        public IRevenueStatisticsRepository RevenueStatistics { get; private set; }
         public IUserStatisticsRepository UserStatistics { get; private set; }
        public IAdminChatRepository AdminChats { get; private set; }
        public IAdminBookingRepository AdminBookings { get; private set; }
        public IResourceStatisticsRepository ResourceStatistics { get; private set; }
        public IPasswordResetTokenRepository PasswordResetToken { get; private set; }

        public UnitOfWork(AppDbContext context,IMailService mailService)
        {
            _context = context;
            _mailService = mailService;
            Users = new UserRepository(_context);
            Customers = new CustomerRepository(_context);
            Business = new BusinessRepository(_context,_mailService); 
            Posts = new PostRepository(_context);
            Chats= new ChatRepository(_context);
            Services = new ServiceRepository(_context);
            Options = new ServiceOptionRepository(_context);
            CustomerService = new CustomerServiceRepository(_context);
            Bookings = new BookingRepository(_context);
            Payments = new PaymentRepository(_context);
            ServicesManagements = new ServiceManagementRepository(_context);
            AdminWallets = new AdminWalletRepository(_context);
            Reviews = new ServiceReviewRepository(_context);
            ServiceCategories = new ServiceCategoryRepository(_context);
            Profiles = new  ProfileRepository(_context);
            Placements = new PlaceRepository(_context);
            BusinessWallets = new BusinessWalletRepository(_context);
            BusinessBanks = new BusinessBankRepository(_context);
            RevenueStatistics = new RevenueStatisticsRepository(_context);
            UserStatistics = new UserStatisticsRepository(_context);
            AdminChats= new AdminChatRepository(_context);
            AdminBookings = new AdminBookingRepository(_context);
            ResourceStatistics = new ResourceStatisticsRepository(_context);
            PasswordResetToken = new PasswordResetTokenRepository(_context);


        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            
            return await _context.Database.BeginTransactionAsync();
        }
    }
}