using LocalTourism.Application.DTOs.Auth;
using LocalTourism.Application.DTOs.Business;
using LocalTourism.Application.DTOs.Customer;
using LocalTourism.Domain.DTOs;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // 1. Đăng ký chung (Chỉ Email/Pass)
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDTO request)
        {
            try
            {
                var result = await _authService.RegisterAsync(request);
                return Ok(new { message = "Đăng ký tài khoản thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // 2. Đăng ký Khách hàng (Kèm Profile cá nhân)
        [HttpPost("register-customer")]
        public async Task<IActionResult> RegisterCustomer([FromBody] CustomerDTO customerDto, [FromQuery] string password)
        {
            try
            {
                var result = await _authService.RegisterCustomerAsync(customerDto, password);
                return Ok(new { message = "Đăng ký thông tin khách hàng thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // 3. Đăng ký Doanh nghiệp (Chờ duyệt)
        [HttpPost("register-business")]
        public async Task<IActionResult> RegisterBusiness([FromBody] BusinessDTO businessDto, [FromQuery] string password)
        {
            try
            {
                var result = await _authService.RegisterBusinessAsync(businessDto, password);
                return Ok(new { message = "Gửi hồ sơ đăng ký thành công! Vui lòng đợi Admin duyệt." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // 4. Đăng nhập
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDTO login)
        {
            try
            {
                var token = await _authService.LoginAsync(login);
                return Ok(new
                {
                    token = token,
                    message = "Đăng nhập thành công"
                });
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }



        // dang xuat 
        [Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
                if (userIdClaim == null) return Unauthorized();

                var userId = int.Parse(userIdClaim.Value);

                await _authService.LogoutAsync(userId);

                return Ok(new { message = "Đăng xuất thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = "Lỗi khi đăng xuất", error = ex.Message });
            }
        }
        // lay user profile
        [HttpGet("profile/{id}")]
        public async Task<IActionResult> GetProfile(int id)
        {
            try
            {
                var userProfile = await _authService.GetUserProfileAsync(id);

                return Ok(userProfile);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto dto)
        {
            await _authService.ForgotPasswordAsync(dto);
            return Ok(new { message = "Nếu email tồn tại, mã OTP đã được gửi." });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var token = await _authService.VerifyOtpAsync(dto);
            if (token == null)
                return BadRequest(new { message = "OTP không hợp lệ hoặc đã hết hạn." });

            return Ok(new { resetToken = token });
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordDto dto)
        {
            var ok = await _authService.ResetPasswordAsync(dto);
            if (!ok)
                return BadRequest(new { message = "Token không hợp lệ hoặc đã hết hạn." });

            return Ok(new { message = "Đặt lại mật khẩu thành công." });
        }
    }
}