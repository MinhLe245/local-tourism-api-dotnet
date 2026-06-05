using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

public class BookingRepository : IBookingRepository
{
    private readonly AppDbContext _context;

    public BookingRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Booking> CreateBookingAsync(Booking booking)
    {
        try
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == booking.UserId);
            var customerExists = await _context.CustomersProfiles.AnyAsync(c => c.Id == booking.CustomerId);

            if (!userExists || !customerExists)
                throw new Exception($"Lỗi: User({userExists}) hoặc Customer({customerExists}) không tồn tại!");

            foreach (var detail in booking.Details)
            {
                var option = await _context.ServiceOptions
                    .FirstOrDefaultAsync(so => so.Id == detail.OptionId);

                if (option == null)
                    throw new Exception($"Không tìm thấy dịch vụ ID {detail.OptionId}");

                var available = await GetAvailableByDateAsync(detail.OptionId, detail.CheckinDate);

                if (available < detail.Quantity)
                    throw new Exception(
                        $"Ngày {detail.CheckinDate:dd/MM/yyyy}: '{option.Name}' chỉ còn {available} chỗ, không đủ {detail.Quantity} yêu cầu!"
                    );

                option.AvailableInventory = available - detail.Quantity;
                _context.ServiceOptions.Update(option);
            }

            booking.CreatedAt = DateTime.Now;

            AutoSyncBookingStatus(booking);

            await _context.Bookings.AddAsync(booking);
            return booking;
        }
        catch (DbUpdateException ex)
        {
            throw new Exception("Lỗi CSDL: " + (ex.InnerException?.Message ?? ex.Message));
        }
    }

    public async Task<Booking?> GetByIdAsync(int id)
    {
        var booking = await _context.Bookings
            .Include(b => b.Details)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (booking != null)
        {
            AutoSyncBookingStatus(booking);
            await _context.SaveChangesAsync();
        }

        return booking;
    }

    public async Task<IEnumerable<Booking>> GetBookingsByBusinessAsync(int businessId)
    {
        var bookings = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.CustomerProfile)
            .Include(b => b.Details)
                .ThenInclude(d => d.ServiceOption)
                    .ThenInclude(o => o.Service)
            .Where(b => b.Details.Any(d => d.ServiceOption.Service.BusinessId == businessId))
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        foreach (var booking in bookings)
        {
            AutoSyncBookingStatus(booking);
        }

        await _context.SaveChangesAsync();

        return bookings;
    }

    public async Task<IEnumerable<Booking>> GetBookingsByCustomerAsync(int customerId, byte? status = null)
    {
        var query = _context.Bookings
            .Include(b => b.User)
            .Include(b => b.CustomerProfile)
            .Include(b => b.Details)
                .ThenInclude(d => d.ServiceOption)
                    .ThenInclude(o => o.Service)
            .Where(b => b.CustomerId == customerId);

        var bookings = await query
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        foreach (var booking in bookings)
        {
            AutoSyncBookingStatus(booking);
        }

        await _context.SaveChangesAsync();

        if (status.HasValue)
        {
            bookings = bookings
                .Where(b => b.Status == status.Value)
                .ToList();
        }

        return bookings;
    }

    public async Task UpdateStatusAsync(int bookingId, byte newStatus)
    {
        var booking = await _context.Bookings
            .Include(b => b.Details)
            .FirstOrDefaultAsync(b => b.Id == bookingId);

        if (booking == null)
            throw new Exception("Không tìm thấy booking");

        AutoSyncBookingStatus(booking);

        var today = DateTime.Now.Date;
        var checkoutDate = GetCheckoutDate(booking);

        if (newStatus == 1)
        {
            if (booking.Status != 0)
                throw new Exception("Chỉ booking đang chờ mới được xác nhận.");

            booking.Status = 1;
        }
        else if (newStatus == 3)
        {
            if (booking.Status != 2)
                throw new Exception("Chỉ booking đang thực hiện mới được hoàn thành.");

            if (today < checkoutDate)
                throw new Exception($"Chưa thể hoàn thành. Booking chỉ được hoàn thành từ ngày {checkoutDate:dd/MM/yyyy}.");

            booking.Status = 3;
        }
        else
        {
            throw new Exception("Không được cập nhật trạng thái này.");
        }

        _context.Bookings.Update(booking);
    }

    public async Task<List<int>> GetReviewedBookingIdsAsync(int customerId)
    {
        return await _context.ServiceReviews
            .Select(r => r.BookingId)
            .Distinct()
            .ToListAsync();
    }

    public IQueryable<Booking> GetAll()
    {
        return _context.Bookings.AsQueryable();
    }

    public async Task<Booking?> GetByBookingCodeAsync(string bookingCode)
    {
        var booking = await _context.Bookings
            .Include(b => b.User)
                .ThenInclude(u => u.BusinessProfile)
            .Include(b => b.Details)
                .ThenInclude(d => d.ServiceOption)
                    .ThenInclude(o => o.Service)
            .FirstOrDefaultAsync(b => b.BookingCode == bookingCode);

        if (booking != null)
        {
            AutoSyncBookingStatus(booking);
            await _context.SaveChangesAsync();
        }

        return booking;
    }

    public async Task<int> GetAvailableByDateAsync(int optionId, DateTime checkinDate)
    {
        var option = await _context.ServiceOptions.FindAsync(optionId);

        if (option == null)
            return 0;

        var bookedQty = await _context.BookingDetails
            .Where(d =>
                d.OptionId == optionId &&
                d.CheckinDate.Date == checkinDate.Date &&
                d.Booking.Status != 4
            )
            .SumAsync(d => (int?)d.Quantity) ?? 0;

        return option.TotalInventory - bookedQty;
    }

    public void Update(Booking booking)
    {
        AutoSyncBookingStatus(booking);
        _context.Bookings.Update(booking);
    }

    private void AutoSyncBookingStatus(Booking booking)
    {
        if (booking.Status == 3 || booking.Status == 4)
            return;

        var today = DateTime.Now.Date;

        if (booking.PaymentStatus == 2 && booking.Status == 0)
        {
            booking.Status = 1;
        }

        if (booking.Status == 1 && booking.Details.Any())
        {
            var checkinDate = GetCheckinDate(booking);

            if (today >= checkinDate)
            {
                booking.Status = 2;
            }
        }
    }

    private DateTime GetCheckinDate(Booking booking)
    {
        if (booking.Details == null || !booking.Details.Any())
            return DateTime.Now.Date;

        return booking.Details.Min(d => d.CheckinDate.Date);
    }

    private DateTime GetCheckoutDate(Booking booking)
    {
        if (booking.Details == null || !booking.Details.Any())
            return DateTime.Now.Date;

        return booking.Details.Max(d =>
            d.CheckinDate.Date.AddDays(GetBookingNights(d))
        );
    }

    private int GetBookingNights(BookingDetail detail)
    {
        return detail.Quantity <= 0 ? 1 : detail.Quantity;
    }
    public async Task<IEnumerable<Booking>> GetBookingsByBusinessAndDateAsync(
    int businessId,
    DateTime date)
    {
        var targetDate = date.Date;

        var bookings = await _context.Bookings
            .Include(b => b.User)
            .Include(b => b.CustomerProfile)
            .Include(b => b.Details)
                .ThenInclude(d => d.ServiceOption)
                    .ThenInclude(o => o.Service)
            .Where(b =>
                b.Status != 4 &&
                b.Details.Any(d =>
                    d.ServiceOption.Service.BusinessId == businessId &&
                    d.CheckinDate.Date == targetDate
                )
            )
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

        foreach (var booking in bookings)
        {
            AutoSyncBookingStatus(booking);
        }

        await _context.SaveChangesAsync();

        return bookings;
    }
}