using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Application.Jobs
{
    public class BookingAutoExpireJob
    {
        private readonly AppDbContext _context;

        public BookingAutoExpireJob(AppDbContext context)
        {
            _context = context;
        }

        public async Task ExecuteAsync()
        {
            var deadline = DateTime.Now.AddHours(-24);

            var expiredBookings = await _context.Bookings
                .Include(b => b.Details)
                .Where(b =>
                    b.IsReminderSent == true &&
                    b.ReminderSentAt.HasValue &&
                    b.ReminderSentAt.Value <= deadline &&
                    b.PaymentMethod == 0 &&
                    b.Status == 1 &&
                    b.Status != 4
                )
                .ToListAsync();

            foreach (var booking in expiredBookings)
            {
                booking.Status = 4; // Hủy

                foreach (var detail in booking.Details)
                {
                    var option = await _context.ServiceOptions
                        .FirstOrDefaultAsync(o => o.Id == detail.OptionId);

                    if (option != null)
                    {
                        option.AvailableInventory += detail.Quantity;
                    }
                }
            }

            if (expiredBookings.Any())
                await _context.SaveChangesAsync();
        }
    }
}