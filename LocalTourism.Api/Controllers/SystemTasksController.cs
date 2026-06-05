using LocalTourism.Application.Interfaces;
using LocalTourism.Application.Services;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SkiaSharp;
using System;
using System.Linq;
using System.Threading.Tasks;

[Route("api/[controller]")]
[ApiController]
public class SystemTasksController : ControllerBase
{
    private readonly IMailService _mailService;
    private readonly IOnePayService _onePayService;
    private readonly IUnitOfWork _unitOfWork;

    public SystemTasksController(IMailService mailService, IOnePayService onePayService, IUnitOfWork unitOfWork)
    {
        _mailService = mailService;
        _onePayService = onePayService;
        _unitOfWork = unitOfWork;
    }

    [HttpGet("remind-payments")]
    public async Task<IActionResult> RemindPayments()
    {
        var targetDate = DateTime.Now.AddDays(3).Date;

        var bookings = await _unitOfWork.Bookings.GetAll()
            .Include(b => b.Details)
            .Where(b => b.PaymentMethod == 0
                     && b.Status == 1
                     && b.IsReminderSent == false)
            .ToListAsync();

        var remindList = bookings
            .Where(b => b.Details.Any() && b.Details.Min(d => d.CheckinDate).Date == targetDate)
            .ToList();

        int sentCount = 0;
        foreach (var b in remindList)
        {
            try
            {
                string paymentUrl = $"http://localhost:5173/checkout?code={b.BookingCode}";
                DateTime minCheckIn = b.Details.Min(d => d.CheckinDate);

                await _mailService.SendPaymentReminderEmailAsync(
                    b.CustomerEmail ?? "",
                    b.CustomerFullName ?? "Khách hàng",
                    b.BookingCode,
                    b.TotalPrice,
                    minCheckIn,
                    paymentUrl
                );

                b.IsReminderSent = true;
                b.ReminderSentAt = DateTime.Now;
                _unitOfWork.Bookings.Update(b);

                sentCount++;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi gửi mail cho đơn {b.BookingCode}: {ex.Message}");
            }
        }

        await _unitOfWork.CompleteAsync();

        return Ok(new { Message = $"Gửi thành công {sentCount} email.", TargetDate = targetDate.ToString("dd/MM/yyyy") });
    }
    [HttpGet("create-onepay-url")]
    public async Task<IActionResult> CreateOnePayUrl([FromQuery] string bookingCode)
    {
        var booking = await _unitOfWork.Bookings.GetByBookingCodeAsync(bookingCode);
        if (booking == null) return NotFound("Không tìm thấy đơn hàng");

        var existingPayment = await _unitOfWork.Payments.GetPaymentByBookingIdAsync(booking.Id);

        if (existingPayment != null && existingPayment.Status == 2)
        {
            return BadRequest("Đơn hàng này đã được thanh toán thành công.");
        }

        var firstDetail = booking.Details.FirstOrDefault();
        if (firstDetail == null) return BadRequest("Đơn hàng không có chi tiết dịch vụ");

        var businessId = firstDetail.BusinessId;

        if (businessId <= 0) return BadRequest("Không tìm thấy thông tin doanh nghiệp.");

        decimal commissionRate = 0.1m;
        decimal totalAmount = booking.TotalPrice;
        decimal commissionAmount = totalAmount * commissionRate;
        decimal businessAmount = totalAmount - commissionAmount;

        var randomPart = Guid.NewGuid().ToString("N").Substring(0, 8);
        string transactionCode = $"PAY-{booking.Id}-{randomPart}";

        if (existingPayment == null)
        {
            existingPayment = new Payment
            {
                BookingId = booking.Id,
                UserId = booking.UserId,
                BusinessId = businessId,
                TotalAmount = totalAmount,
                CommissionAmount = commissionAmount,
                BusinessAmount = businessAmount,
                TransactionCode = transactionCode,
                Status = (byte)1,
                PaymentType = (byte)1,
                PaymentMethod = (byte)1,
                TransactionDate = DateTime.Now
            };

            await _unitOfWork.Payments.CreatePaymentAsync(existingPayment);
        }
        else
        {
            existingPayment.TransactionCode = transactionCode;
            existingPayment.TotalAmount = totalAmount;
            existingPayment.CommissionAmount = commissionAmount;
            existingPayment.BusinessAmount = businessAmount;
            existingPayment.TransactionDate = DateTime.Now;
            existingPayment.Status = (byte)1;
        }

        booking.IsReminderSent = true;
        booking.ReminderSentAt = DateTime.Now;
        booking.UpdatedAt = DateTime.Now;

        try
        {
            await _unitOfWork.CompleteAsync();

            var url = _onePayService.CreatePaymentUrl(existingPayment, HttpContext);
            return Ok(new { url, transactionCode = existingPayment.TransactionCode });
        }
        catch (Exception ex)
        {
            return BadRequest($"Lỗi lưu DB: {ex.InnerException?.Message ?? ex.Message}");
        }
    }
    [HttpGet("confirm-payment-onepay")]
    public async Task<IActionResult> ConfirmPaymentOnePay()
    {
        var txnRef = Request.Query["vpc_MerchTxnRef"].ToString();
        var responseCode = Request.Query["vpc_TxnResponseCode"].ToString();

        try
        {
            var isValid = _onePayService.ValidateSignature(Request.Query);
            if (!isValid)
                return Redirect("http://localhost:5173/payment-failed?reason=invalid_signature");

            var payment = await _unitOfWork.Payments.GetPaymentByTransactionCodeAsync(txnRef);

            if (payment == null)
                return Redirect("http://localhost:5173/payment-failed?reason=payment_not_found");

            payment.ResponseCode = responseCode;
            payment.GatewayTransactionId = Request.Query["vpc_TransactionNo"].ToString();
            payment.RawResponse = Request.QueryString.ToString();
            payment.UpdatedAt = DateTime.Now;

            if (responseCode == "0")
            {
                payment.Status = 2;

                var booking = await _unitOfWork.Bookings.GetByIdAsync(payment.BookingId);
                if (booking != null)
                {
                    booking.Status = 2;
                    booking.PaymentStatus = 2;
                    booking.UpdatedAt = DateTime.Now;
                }
            }
            else
            {
                payment.Status = 3;
            }

            await _unitOfWork.CompleteAsync();

            if (responseCode == "0")
            {
                var bookingCode = payment.Booking?.BookingCode ?? "N/A";
                var transCode = payment.TransactionCode;
                var updatedAt = payment.UpdatedAt?.ToString("yyyy-MM-dd HH:mm:ss");

                return Redirect($"http://localhost:5173/payment-success?code={bookingCode}&transCode={transCode}&date={updatedAt}");
            }

            return Redirect($"http://localhost:5173/payment-failed?code={payment.ResponseCode}");
        }
        catch (Exception ex)
        {
            return Redirect($"http://localhost:5173/payment-failed?reason=server_error&msg={ex.Message}");
        }
        }
        // lay thoong tin theo booking code 

        [HttpGet("booking-info")]
        public async Task<IActionResult> GetBookingInfo([FromQuery] string bookingCode)
        {
            var booking = await _unitOfWork.Bookings.GetByBookingCodeAsync(bookingCode);
            if (booking == null) return NotFound("Không tìm thấy đơn hàng");

            var result = new
            {
                bookingCode = booking.BookingCode,
                customerFullName = booking.CustomerFullName,
                customerEmail = booking.CustomerEmail,
                customerPhone = booking.CustomerPhone,
                totalPrice = booking.TotalPrice,
                status = booking.Status,
                createdAt = booking.CreatedAt,
                details = booking.Details.Select(d => new
                {
                    optionName = d.ServiceOption?.Name ?? "",
                    serviceName = d.ServiceOption?.Name ?? "",
                    checkinDate = d.CheckinDate,
                    checkoutDate = d.CheckoutDate,
                    quantity = d.Quantity,
                    unitPrice = d.UnitPrice,
                    totalPrice = d.SubTotal,
                })
            };

            return Ok(result);
        }
    }
