using AutoMapper;
using LocalTourism.Api.Hubs;
using LocalTourism.Application.DTOs;
using LocalTourism.Application.Services;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IHubContext<PaymentHub> _hubContext;
        private readonly PaymentService _paymentService;
        private readonly IOnePayService _onePayService;

        public PaymentController(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IHubContext<PaymentHub> hubContext,
            IPaymentService paymentService,
            IOnePayService onePayService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _hubContext = hubContext;
            _paymentService = (PaymentService)paymentService;
            _onePayService = onePayService;
        }

        [HttpPost("create-payment")]
        public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentDTO dto)
        {
            var url = await _paymentService.CreatePaymentAsync(dto, HttpContext);
            return Ok(new { paymentUrl = url });
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserPayments(int userId)
        {
            var payments = await _unitOfWork.Payments.GetPaymentsByUserIdAsync(userId);
            return Ok(_mapper.Map<IEnumerable<PaymentDTO>>(payments));
        }

        [HttpGet("get-checkout-url")]
        public async Task<IActionResult> GetCheckoutUrl([FromQuery] string bookingCode)
        {
            var booking = await _unitOfWork.Payments.GetByBookingCodeAsync(bookingCode);

            if (booking == null)
                return NotFound(new { message = "Không tìm thấy đơn hàng tương ứng." });

            if (booking.Status == 2)
                return BadRequest(new { message = "Đơn hàng này đã được thanh toán trước đó." });

            try
            {
                var payment = new Payment
                {
                    BookingId = booking.Id,
                    TotalAmount = booking.TotalPrice,
                    TransactionCode = booking.BookingCode + DateTime.Now.ToString("HHmmss")
                };

                string url = _onePayService.CreatePaymentUrl(payment, HttpContext);
                return Ok(new { url });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi tạo link thanh toán", error = ex.Message });
            }
        }
    }
}