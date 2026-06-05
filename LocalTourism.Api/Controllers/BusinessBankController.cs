using LocalTourism.Application.DTOs;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace LocalTourism.API.Controllers
{
    [Route("api/business-bank")]
    [ApiController]
    public class BusinessBankController : ControllerBase
    {
        private readonly IBusinessBankRepository _bankRepo;
        private readonly IMemoryCache _cache;
        private readonly IUnitOfWork _unitOfWork;

        public BusinessBankController(
            IBusinessBankRepository bankRepo,
            IMemoryCache cache,
            IUnitOfWork unitOfWork)
        {
            _bankRepo = bankRepo;
            _cache = cache;
            _unitOfWork = unitOfWork;
        }

        [HttpPost("send-code")]
        public IActionResult SendCode([FromBody] SendBankCodeDTO dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                if (dto.BusinessId <= 0)
                    return BadRequest(new { message = "BusinessId không hợp lệ" });

                var code = "123456";
                var cacheKey = $"BANK_CODE_{dto.BusinessId}";

                _cache.Set(cacheKey, new PendingBankLink
                {
                    Code = code,
                    BankName = dto.BankName,
                    CardNumber = dto.CardNumber,
                    AccountHolder = dto.AccountHolder,
                    RegisteredDate = dto.RegisteredDate
                }, TimeSpan.FromMinutes(5));

                return Ok(new
                {
                    message = "Gửi mã xác thực thành công",
                    code = code
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi server khi gửi mã xác thực",
                    error = ex.Message,
                    inner = ex.InnerException?.Message
                });
            }
        }

        [HttpPost("verify-and-link")]
        public async Task<IActionResult> VerifyAndLink([FromBody] VerifyBusinessBankDTO dto)
        {
            if (dto.BusinessId <= 0)
                return BadRequest(new { message = "BusinessId không hợp lệ" });

            if (string.IsNullOrWhiteSpace(dto.VerificationCode))
                return BadRequest(new { message = "Vui lòng nhập mã xác thực" });

            var cacheKey = $"BANK_CODE_{dto.BusinessId}";

            if (!_cache.TryGetValue(cacheKey, out PendingBankLink? pending) || pending == null)
            {
                return BadRequest(new { message = "Mã xác thực đã hết hạn hoặc chưa được gửi" });
            }

            if (dto.VerificationCode != "123456")
            {
                return BadRequest(new { message = "Mã xác thực không đúng" });
            }

            var existingBank = await _bankRepo.GetByBusinessIdAsync(dto.BusinessId);

            if (existingBank == null)
            {
                var bank = new BusinessBank
                {
                    BusinessId = dto.BusinessId,
                    BankName = pending.BankName,
                    CardNumber = pending.CardNumber,
                    AccountHolder = pending.AccountHolder,
                    RegisteredDate = pending.RegisteredDate,
                };

                await _bankRepo.CreateAsync(bank);
            }
            else
            {
                existingBank.BankName = pending.BankName;
                existingBank.CardNumber = pending.CardNumber;
                existingBank.AccountHolder = pending.AccountHolder;
                existingBank.RegisteredDate = pending.RegisteredDate;

                await _bankRepo.UpdateAsync(existingBank);
            }
            await _unitOfWork.CompleteAsync();
            _cache.Remove(cacheKey);

            return Ok(new { message = "Liên kết ngân hàng thành công" });
        }

        private class PendingBankLink
        {
            public string Code { get; set; } = string.Empty;
            public string BankName { get; set; } = string.Empty;
            public string CardNumber { get; set; } = string.Empty;
            public string AccountHolder { get; set; } = string.Empty;
            public string RegisteredDate { get; set; } = string.Empty;
        }
        [HttpGet("{businessId:int}")]
        public async Task<IActionResult> GetByBusinessId(int businessId)
        {
            if (businessId <= 0)
                return BadRequest(new { message = "BusinessId không hợp lệ" });

            var bank = await _bankRepo.GetByBusinessIdAsync(businessId);

            if (bank == null)
                return NotFound(new { message = "Doanh nghiệp chưa liên kết ngân hàng" });

            return Ok(new
            {
                bank.Id,
                bank.BusinessId,
                bank.BankName,
                bank.CardNumber,
                bank.AccountHolder,
                bank.RegisteredDate
            });
        }
    }

}