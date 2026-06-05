using LocalTourism.Application.DTOs.Auth;
using LocalTourism.Application.DTOs.Business;
using LocalTourism.Application.DTOs.Customer;
using LocalTourism.Domain.DTOs;
namespace LocalTourism.Domain.Interfaces
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(RegisterDTO register);
        Task<LoginResponseDTO> LoginAsync(LoginDTO login);
        Task<bool> RegisterBusinessAsync(BusinessDTO businessDto, string password);
        Task<bool> RegisterCustomerAsync(CustomerDTO customerDto, string password);
        Task LogoutAsync(int userId);
        Task<object> GetUserProfileAsync(int userId);
        Task<bool> ForgotPasswordAsync(ForgotPasswordRequestDto dto);
        Task<string?> VerifyOtpAsync(VerifyOtpDto dto);
        Task<bool> ResetPasswordAsync(ResetPasswordDto dto);

    }
}