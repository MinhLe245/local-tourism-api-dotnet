using LocalTourism.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;

namespace LocalTourism.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; } 
        public DbSet<PasswordResetToken> PasswordResetTokens { get; set; }
        public DbSet<CustomerProfile> CustomersProfiles { get; set; }
        public DbSet<BusinessProfile> BusinessProfiles { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<ServiceReview> ServiceReviews { get; set; }
        public DbSet<ServiceOption> ServiceOptions { get; set; }
        public DbSet<RoomChat> RoomChats { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<PostLike> PostLikes { get; set; }
        public DbSet<PostComment> PostComments { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<ChatMessage> ChatMessages { get; set; }
        public DbSet<BusinessBank> BusinessBanks { get; set; }
        public DbSet<BussinessWallet> BussinessWallets { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<BookingDetail> BookingDetails { get; set; }
        public DbSet<AdminTransaction> AdminTransactions { get; set; }
        public DbSet<AdminWallet> AdminWallets { get; set; }
        public DbSet<ServiceCategory> ServiceCategories { get; set; }
        public DbSet<Place> Places {  get; set; }
        public DbSet<PlaceLike> PlaceLikes { get; set; }
        public DbSet<ServiceUpdateRequest> ServiceUpdateRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- TÀI CHÍNH & THANH TOÁN ---
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.Property(p => p.TotalAmount).HasPrecision(18, 2);
                entity.Property(p => p.CommissionAmount).HasPrecision(18, 2);
                entity.Property(p => p.BusinessAmount).HasPrecision(18, 2);

                
                entity.HasOne(p => p.Booking).WithMany(b => b.Payments).HasForeignKey(p => p.BookingId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(p => p.User).WithMany().HasForeignKey(p => p.UserId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(p => p.Business).WithMany().HasForeignKey(p => p.BusinessId).OnDelete(DeleteBehavior.Restrict);
            });

            // --- ĐẶT CHỖ (BOOKING) ---
            modelBuilder.Entity<Booking>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.BookingCode).IsRequired().HasMaxLength(50);
                entity.HasIndex(e => e.BookingCode).IsUnique();
                entity.Property(e => e.CustomerFullName).HasMaxLength(100);
                entity.Property(e => e.CustomerEmail).HasMaxLength(150);
                entity.Property(e => e.CustomerPhone).HasMaxLength(20);
                entity.Property(e => e.TotalPrice).HasPrecision(18, 2);
                entity.Property(e => e.Note).HasMaxLength(500);

                entity.HasMany(e => e.Details).WithOne(d => d.Booking).HasForeignKey(d => d.BookingId).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(e => e.Payments).WithOne(p => p.Booking).HasForeignKey(p => p.BookingId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(e => e.User).WithMany().HasForeignKey(e => e.UserId).OnDelete(DeleteBehavior.NoAction);
                entity.HasOne(e => e.CustomerProfile).WithMany().HasForeignKey(e => e.CustomerId).OnDelete(DeleteBehavior.NoAction);
            });

            // --- DỊCH VỤ & TUỲ CHỌN ---
            modelBuilder.Entity<Service>(entity =>
            {
                entity.Property(s => s.Name).IsRequired().HasMaxLength(255);
                entity.Property(s => s.Address).IsRequired().HasMaxLength(500);
                entity.HasIndex(s => s.BusinessId);

                entity.HasOne(s => s.BusinessProfile).WithMany(b => b.Services).HasForeignKey(s => s.BusinessId).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(s => s.ServiceOptions).WithOne(so => so.Service).HasForeignKey(so => so.ServiceId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(s => s.ServiceCategory)
                           .WithMany(sc => sc.Services)
                             .HasForeignKey(s => s.ServiceCategoryId) 
                                 .OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(s => s.ServiceReviews).WithOne(sr => sr.Service).HasForeignKey(sr => sr.ServiceId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<ServiceOption>(entity =>
            {
                entity.Property(so => so.Price).HasPrecision(18, 2);
                entity.Property(so => so.Name).IsRequired().HasMaxLength(255);
                entity.Property(so => so.TotalInventory).HasDefaultValue(1);
                entity.Property(so => so.AvailableInventory).HasDefaultValue(1);

                entity.HasOne(so => so.Service).WithMany(s => s.ServiceOptions).HasForeignKey(so => so.ServiceId).OnDelete(DeleteBehavior.Cascade);
                entity.HasMany(so => so.BookingDetails).WithOne(bd => bd.ServiceOption).HasForeignKey(bd => bd.OptionId).OnDelete(DeleteBehavior.Restrict);
            });

            // --- ĐÁNH GIÁ & PHẢN HỒI ---
            modelBuilder.Entity<ServiceReview>(entity =>
            {
                entity.HasKey(r => r.Id); 
                entity.Property(r => r.Content).IsRequired().HasMaxLength(2000);
                entity.Property(r => r.Title).HasMaxLength(200);
                entity.Property(r => r.ReplyContent).HasMaxLength(2000);

                entity.HasIndex(r => r.ServiceId);
                entity.HasIndex(r => r.UserId);
                entity.HasIndex(r => r.BookingId);

                entity.HasOne(r => r.Service)
                      .WithMany(s => s.ServiceReviews)
                      .HasForeignKey(r => r.ServiceId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.User)
                      .WithMany(u => u.ServiceReviews)
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.NoAction);

                entity.HasOne(r => r.Booking)
                      .WithOne() 
                      .HasForeignKey<ServiceReview>(r => r.BookingId)
                      .OnDelete(DeleteBehavior.NoAction);
            });

            // --- CHI TIẾT ĐẶT CHỖ ---
            modelBuilder.Entity<BookingDetail>(entity =>
            {
                entity.Property(bd => bd.UnitPrice).HasPrecision(18, 2);
                entity.Property(bd => bd.SubTotal).HasPrecision(18, 2);

                entity.HasOne(bd => bd.Booking).WithMany(b => b.Details).HasForeignKey(bd => bd.BookingId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(bd => bd.ServiceOption).WithMany(so => so.BookingDetails).HasForeignKey(bd => bd.OptionId).OnDelete(DeleteBehavior.Restrict);
                entity.HasOne(bd => bd.Business).WithMany().HasForeignKey(bd => bd.BusinessId).OnDelete(DeleteBehavior.NoAction);
            });

            // --- TƯƠNG TÁC XÃ HỘI (POST, LIKE, COMMENT, FOLLOW) ---
            modelBuilder.Entity<PostComment>(entity =>
            {
                entity.Property(c => c.Content).IsRequired().HasMaxLength(1000);
                entity.HasOne(c => c.Posts).WithMany(p => p.PostComments).HasForeignKey(c => c.PostId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(c => c.Users).WithMany(u => u.PostComments).HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<PostLike>(entity =>
            {
                entity.HasKey(l => new { l.UserId, l.PostId });
                entity.HasOne(l => l.Posts).WithMany(p => p.PostLikes).HasForeignKey(l => l.PostId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(l => l.User).WithMany(u => u.PostLikes).HasForeignKey(l => l.UserId).OnDelete(DeleteBehavior.NoAction);
            });

            //chat va thong bao 

            modelBuilder.Entity<ChatMessage>(entity =>
            {
                entity.Property(m => m.Content).IsRequired().HasMaxLength(2000);
                entity.Property(m => m.ImageUrl).HasMaxLength(500);
                entity.HasIndex(m => new { m.RoomId, m.SentAt });

                entity.HasOne(m => m.Room).WithMany(r => r.ChatMessages).HasForeignKey(m => m.RoomId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(m => m.User).WithMany().HasForeignKey(m => m.SenderId).OnDelete(DeleteBehavior.NoAction);
            });

            modelBuilder.Entity<RoomChat>(entity =>
            {
                entity.HasOne(r => r.User1)
                      .WithMany()
                      .HasForeignKey(r => r.User1Id)
                      .OnDelete(DeleteBehavior.Restrict); 

              
                entity.HasOne(r => r.User2)
                      .WithMany()
                      .HasForeignKey(r => r.User2Id)
                      .OnDelete(DeleteBehavior.Restrict); 
            });

            // user ,customer , business

            modelBuilder.Entity<User>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.Phone).IsUnique();
                entity.Property(u => u.Email).IsRequired().HasMaxLength(100);
                entity.Property(u => u.PasswordHash).IsRequired().HasMaxLength(255);
                entity.Property(u => u.Phone).IsRequired().HasMaxLength(10);

                entity.HasOne(u => u.CustomerProfile).WithOne(cp => cp.User).HasForeignKey<CustomerProfile>(cp => cp.UserId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(u => u.BusinessProfile).WithOne(bp => bp.User).HasForeignKey<BusinessProfile>(bp => bp.UserId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<BusinessProfile>(entity =>
            {
                entity.HasOne(b => b.BussinessWallets).WithOne(w => w.BusinessProfile).HasForeignKey<BussinessWallet>(w => w.BusinessId).OnDelete(DeleteBehavior.Cascade);
                entity.HasOne(b => b.BusinessBank).WithOne(bb => bb.BusinessProfile).HasForeignKey<BusinessBank>(bb => bb.BusinessId).OnDelete(DeleteBehavior.Cascade);
            });
            // --- TÀI CHÍNH ADMIN (Khắc phục các dòng Warning) ---
            modelBuilder.Entity<AdminTransaction>(entity =>
            {
                entity.Property(e => e.Amount).HasPrecision(18, 2);
                entity.Property(e => e.BalanceAfter).HasPrecision(18, 2);
            });

            modelBuilder.Entity<AdminWallet>(entity =>
            {
                entity.Property(e => e.CommissionBalance).HasPrecision(18, 2);
                entity.Property(e => e.PendingPayout).HasPrecision(18, 2);
                entity.Property(e => e.TotalBalance).HasPrecision(18, 2);
            });
            // places 
            modelBuilder.Entity<PlaceLike>()
                 .HasIndex(pl => new { pl.PlaceId, pl.UserId })
                 .IsUnique();
            modelBuilder.Entity<Place>()
                 .HasOne(p => p.User)
                 .WithMany(u => u.Places)
                 .HasForeignKey(p => p.UserId)
                 .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PlaceLike>()
                .HasOne(pl => pl.User)
                .WithMany(u => u.PlaceLikes)
                .HasForeignKey(pl => pl.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PlaceLike>()
                .HasOne(pl => pl.Place)
                .WithMany(p => p.PlaceLikes)
                .HasForeignKey(pl => pl.PlaceId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}