using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Interfaces
{
    public interface IBookingRepository
    {
        Task<Booking> CreateBookingAsync(Booking booking);
        Task<Booking?> GetByIdAsync(int id);
        Task<IEnumerable<Booking>> GetBookingsByBusinessAsync(int businessId);
        Task<IEnumerable<Booking>> GetBookingsByCustomerAsync(int customerId, byte? status = null);
        Task<List<int>> GetReviewedBookingIdsAsync(int customerId);
        Task<Booking?> GetByBookingCodeAsync(string bookingCode);
        IQueryable<Booking> GetAll();
        Task UpdateStatusAsync(int bookingId, byte newStatus);
        Task<int> GetAvailableByDateAsync(int optionId, DateTime checkinDate);
        void Update(Booking booking);
        Task<IEnumerable<Booking>> GetBookingsByBusinessAndDateAsync(int businessId,DateTime date);

    }
}
