using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.DTOs.Booking;
using LocalTourism.Domain.Interfaces;

namespace LocalTourism.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingController(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        //  tao booking 

        [HttpPost("submit")]
        public async Task<IActionResult> SubmitBooking([FromBody] BookingDTO dto)
        {
            try
            {
                var bookingEntity = _mapper.Map<Booking>(dto);

                if (string.IsNullOrEmpty(bookingEntity.BookingCode))
                    bookingEntity.BookingCode = "BK" + DateTime.Now.Ticks.ToString().Substring(10);

                await _unitOfWork.Bookings.CreateBookingAsync(bookingEntity);

                var result = await _unitOfWork.CompleteAsync();


                if (result > 0 || bookingEntity.Id > 0)
                {
                    var response = _mapper.Map<BookingDTO>(bookingEntity);
                    return Ok(new { success = true, message = "Đặt chỗ thành công!", data = response });
                }

                return BadRequest(new { success = false, message = "Lưu dữ liệu thất bại." });
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return BadRequest(new { success = false, message = ex.Message });
            }
        }
        // lay chi tiet 

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookingDetail(int id)
        {
            var booking = await _unitOfWork.Bookings.GetByIdAsync(id);

            if (booking == null)
                return NotFound(new { success = false, message = "Không tìm thấy thông tin đơn hàng." });

            return Ok(new { success = true, data = _mapper.Map<BookingDTO>(booking) });
        }
        // xac nhan booking tu business
        [HttpPut("business-confirm/{id}")]
        public async Task<IActionResult> BusinessConfirmBooking(int id)
        {
            try
            {
                await _unitOfWork.Bookings.UpdateStatusAsync(id, 1);

                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Xác nhận booking thành công"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        // hoàn thành booking tu business
        [HttpPut("business-complete/{id}")]
        public async Task<IActionResult> BusinessCompleteBooking(int id)
        {
            try
            {
                await _unitOfWork.Bookings.UpdateStatusAsync(id, 3);

                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Hoàn thành booking thành công"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        [HttpGet("business-list/{businessId}")]
        public async Task<IActionResult> GetBookingsByBusiness(int businessId)
        {
            var bookings = await _unitOfWork.Bookings.GetBookingsByBusinessAsync(businessId);

            if (bookings == null || !bookings.Any())
            {
                return Ok(new { success = true, data = new List<object>(), message = "Chưa có đơn hàng nào." });
            }

            var result = bookings.Select(b => new {
                BookingId = b.Id,
                BookingCode = b.BookingCode ?? "N/A",
                CustomerName = b.CustomerProfile?.FullName ?? "Khách lẻ",
                CustomerPhone = b.User?.Phone ?? "",
                CustomerEmail = b.User?.Email ?? "",
                ServiceOptionName = b.Details?.FirstOrDefault()?.ServiceOption?.Name ?? "Dịch vụ không xác định",
                Quantity = b.Details?.FirstOrDefault()?.Quantity ?? 0,
                CheckinDate = b.Details?.FirstOrDefault()?.CheckinDate,
                PaymentStatus =b.PaymentStatus,
                SubTotal = b.TotalPrice,
                Status = b.Status,
                Note = b.Note,


                BookingDetails = b.Details?.Select(d => new {
                    DetailId = d.Id,
                    OptionName = d.ServiceOption?.Name ?? "N/A",
                    CheckinDate = d.CheckinDate,
                    CheckoutDate = d.CheckoutDate,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    LineTotal = d.SubTotal, 
                    Status = d.Status
                }).ToList()
            });

            return Ok(new { success = true, data = result });
        }
        [HttpGet("customer-list/{customerId}")]
        public async Task<IActionResult> GetBookingsByCustomer(int customerId, [FromQuery] byte? status)
        {
            var bookings = await _unitOfWork.Bookings.GetBookingsByCustomerAsync(customerId, status);

            if (bookings == null || !bookings.Any())
            {
                return Ok(new { success = true, data = new List<object>(), message = "Chưa có đơn hàng nào." });
            }
            var reviewedIds = await _unitOfWork.Bookings.GetReviewedBookingIdsAsync(customerId);
            var result = bookings.Select(b => new {
                BookingId = b.Id,
                ServiceId = b.Details?.FirstOrDefault()?.ServiceOption?.ServiceId ?? 0,
                BookingCode = b.BookingCode ?? "N/A",
                CustomerEmail = b.User?.Email ?? "",
                BusinessName = b.Details?.FirstOrDefault()?.ServiceOption?.Service?.Name ?? "N/A",
                ServiceOptionName = b.Details?.FirstOrDefault()?.ServiceOption?.Name ?? "Dịch vụ không xác định",
                Quantity = b.Details?.Sum(d => d.Quantity) ?? 0,
                CheckinDate = b.Details?.FirstOrDefault()?.CheckinDate,
                PaymentStatus = b.PaymentStatus,
                SubTotal = b.TotalPrice,
                Status = b.Status, // Trạng thái tổng của đơn hàng (0, 1, 2, 3)
                Note = b.Note,
                IsReviewed = reviewedIds.Contains(b.Id),

                BookingDetails = b.Details?.Select(d => new {
                    DetailId = d.Id, 
                    OptionName = d.ServiceOption?.Name ?? "N/A",
                    CheckinDate = d.CheckinDate,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice,
                    LineTotal = d.SubTotal,
                    Status = d.Status
                }).ToList()
            });

            return Ok(new { success = true, data = result });
        }

        [HttpGet("options/{optionId}/available")]
        public async Task<IActionResult> GetAvailable(int optionId, [FromQuery] DateTime date)
        {
            var available = await _unitOfWork.Bookings.GetAvailableByDateAsync(optionId, date);
            return Ok(new { optionId, date, available });
        }
        // loc do theo ngay cho business 
        [HttpGet("business-by-date/{businessId}")]
        public async Task<IActionResult> GetBookingsByBusinessAndDate(
    int businessId,
    [FromQuery] DateTime date)
        {
            var bookings = await _unitOfWork.Bookings
                .GetBookingsByBusinessAndDateAsync(businessId, date);

            var result = bookings.Select(b => new
            {
                BookingId = b.Id,
                BookingCode = b.BookingCode ?? "N/A",

                CustomerName = b.CustomerProfile?.FullName ?? "Khách lẻ",
                CustomerPhone = b.User?.Phone ?? "",
                CustomerEmail = b.User?.Email ?? "",

                PaymentStatus = b.PaymentStatus,
                Status = b.Status,
                TotalPrice = b.TotalPrice,
                Note = b.Note,

                BookingDetails = b.Details
                    .Where(d =>
                        d.ServiceOption.Service.BusinessId == businessId &&
                        d.CheckinDate.Date == date.Date
                    )
                    .Select(d => new
                    {
                        DetailId = d.Id,
                        OptionId = d.OptionId,

                        ServiceName = d.ServiceOption?.Service?.Name ?? "N/A",
                        OptionName = d.ServiceOption?.Name ?? "N/A",

                        CheckinDate = d.CheckinDate,
                        CheckoutDate = d.CheckoutDate,

                        Quantity = d.Quantity,
                        UnitPrice = d.UnitPrice,
                        LineTotal = d.SubTotal,

                        Status = d.Status
                    })
                    .ToList()
            });

            return Ok(new
            {
                success = true,
                date = date.ToString("dd/MM/yyyy"),
                totalBookings = bookings.Count(),
                data = result
            });
        }
        // hủy
        [HttpPut("business-cancel/{id}")]
        public async Task<IActionResult> BusinessCancelBooking(int id)
        {
            try
            {
                await _unitOfWork.Bookings.UpdateStatusAsync(id, 4);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Hủy booking thành công"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}