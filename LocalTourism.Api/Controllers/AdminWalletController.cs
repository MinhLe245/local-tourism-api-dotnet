using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using NPOI.SS.Formula.Functions;
using System.Threading.Tasks;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminWalletController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminWalletController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

  
        // Lấy 4 chỉ số thống kê ở Dashboard Admin
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetAdminDashboard()
        {
            var summary = await _unitOfWork.AdminWallets.GetAdminWalletAsync();
            if (summary == null) return NotFound("Không tìm thấy thông tin ví Admin.");
            return Ok(summary);
        }

        // Lấy danh sách đơn hàng đã xong > 3 ngày chờ Admin chuyển khoản
        [HttpGet("payout-eligible")]
        public async Task<IActionResult> GetEligiblePayouts()
        {
            var payouts = await _unitOfWork.AdminWallets.GetEligiblePayoutsAsync();
            return Ok(payouts);
        }

        // Xem lịch sử giao dịch 
        [HttpGet("transactions")]
        public async Task<IActionResult> GetTransactionHistory([FromQuery] byte? type)
        {
            var history = await _unitOfWork.AdminWallets.GetTransactionsHistoryAsync(type);
            return Ok(history);
        }

        //Xác nhận đã chuyển khoản cho Doanh nghiệp
        [HttpPost("confirm-payout/{bookingId}")]
        public async Task<IActionResult> ConfirmPayout(int bookingId)
        {
            var success = await _unitOfWork.AdminWallets.ConfirmPayoutAsync(bookingId);

            if (success)
            {
              
                return Ok(new { message = "Xác nhận thanh toán cho doanh nghiệp thành công." });
            }

            return BadRequest("Không thể xác nhận thanh toán. Đơn hàng có thể đã được quyết toán hoặc không tồn tại.");
        }
        // ds giao dịch thành công 
        [HttpGet("successful-payments")]
        public async Task<IActionResult> GetAllSuccessfulPayments()
        {
            var payments = await _unitOfWork.AdminWallets.GetAllSuccessfulPaymentsAsync();
            return Ok(payments);
        }
        // loi nhuan 
        [HttpGet("commission-report")]
        public async Task<IActionResult> GetCommissionReport()
        {
            var result = await _unitOfWork.AdminWallets.GetCommissionReportAsync();
            return Ok(result);
        }
        [HttpGet("cancelled-payments")]
        public async Task<IActionResult> GetCancelledPayments()
        {
            var data = await _unitOfWork.AdminWallets.GetCancelledPaymentsAsync();
            return Ok(data);
        }

        [HttpGet("settled-businesses")]
        public async Task<IActionResult> GetSettledBusinesses()
        {
            var data = await _unitOfWork.AdminWallets.GetSettledBusinessesAsync();
            return Ok(data);
        }
    }
}