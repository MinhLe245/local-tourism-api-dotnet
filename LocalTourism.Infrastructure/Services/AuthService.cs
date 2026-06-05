using LocalTourism.Application.DTOs.Auth;
using LocalTourism.Application.DTOs.Business;
using LocalTourism.Application.DTOs.Customer;
using LocalTourism.Application.Interfaces;
using LocalTourism.Domain.DTOs;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace LocalTourism.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IConfiguration _config;
        private readonly IMailService _mailService;

        public AuthService(IUnitOfWork uow, IConfiguration config, IMailService mailService)
        {
            _uow = uow;
            _config = config;
            _mailService = mailService;
        }

        public async Task<bool> RegisterAsync(RegisterDTO registerDto)
        {
            var userExists = await _uow.Users.GetByEmail(registerDto.Email);
            if (userExists != null) throw new Exception("Email đã tồn tại!");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);

            var newUser = new User
            {
                Email = registerDto.Email,
                Phone = registerDto.Phone,
                PasswordHash = passwordHash,
                Role = 3,
                Status = 1, 
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Users.AddAsync(newUser);
            return await _uow.CompleteAsync() > 0;
        }

        // 2. Đăng ký Khách hàng kèm Profile cá nhân
        public async Task<bool> RegisterCustomerAsync(CustomerDTO customerDto, string password)
        {
            var userExists = await _uow.Users.GetByEmail(customerDto.Email);
            if (userExists != null) throw new Exception("Email đã tồn tại!");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            using var transaction = await _uow.BeginTransactionAsync();
            try
            {
                var newUser = new User
                {
                    Email = customerDto.Email,
                    Phone = customerDto.Phone,
                    PasswordHash = passwordHash,
                    Role = 3,
                    Status = 1,
                    CreatedAt = DateTime.UtcNow
                };

                await _uow.Users.AddAsync(newUser);
                await _uow.CompleteAsync();

                var newProfile = new CustomerProfile
                {
                    UserId = newUser.Id,
                    FullName = customerDto.FullName,
                    Gender = customerDto.Gender,
                    Address = customerDto.Address,
                    Avatar = customerDto.Avatar,
                    DateOfBirth = customerDto.DateOfBirth,
                    CreatedAt = DateTime.UtcNow
                };

                // Nhớ check tên "Customers" trong IUnitOfWork nhé Minh!
                await _uow.Customers.AddAsync(newProfile);
                await _uow.CompleteAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Lỗi đăng ký khách hàng: " + ex.Message);
            }
        }

        // 3. Đăng ký Doanh nghiệp chờ duyệt
        public async Task<bool> RegisterBusinessAsync(BusinessDTO businessDto, string password)
        {
            var userExists = await _uow.Users.GetByEmail(businessDto.Email);
            if (userExists != null) throw new Exception("Email này đã được đăng ký!");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

          
            using var transaction = await _uow.BeginTransactionAsync();
            try
            {
               
                var newUser = new User
                {
                    Email = businessDto.Email,
                    Phone = businessDto.Phone,
                    PasswordHash = passwordHash,
                    Role = 2, // Business
                    Status = 0, // Chờ duyệt
                    CreatedAt = DateTime.UtcNow
                };

                // Thêm User vào Repository
                await _uow.Users.AddAsync(newUser);
                await _uow.CompleteAsync(); // Lưu để lấy newUser.Id cho Profile

                // Tạo thực thể BusinessProfile
                var newProfile = new BusinessProfile
                {
                    UserId = newUser.Id, // Gán ID vừa sinh ra
                    BusinessName = businessDto.Name,
                    Address = businessDto.Address,
                    TaxCode = businessDto.TaxCode,
                    TaxCodeImage = businessDto.TaxCodeImage,
                    OwnerID = businessDto.OwnerID,
                    Description = businessDto.Description,
                    BusinessAvatar = businessDto.BusinessAvatar,
                    Status = 0,
                    CreatedAt = DateTime.UtcNow
                };

           
                await _uow.Business.AddProfileAsync(newProfile);

                // Lưu lần cuối để chốt cả 2 vào DB
                await _uow.CompleteAsync();

                await transaction.CommitAsync();            

                return true;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                throw new Exception("Lỗi hệ thống khi đăng ký: " + ex.InnerException?.Message ?? ex.Message);
            }
        }
        // 4. Đăng nhập
        public async Task<LoginResponseDTO> LoginAsync(LoginDTO login)
        {
            var user = await _uow.Users.GetByEmail(login.Email);

            if (user == null) throw new Exception("Tài khoản không tồn tại!");
            if (!BCrypt.Net.BCrypt.Verify(login.Password, user.PasswordHash))
                throw new Exception("Sai mật khẩu!");
            if (user.Status == 0) throw new Exception("Tài khoản đang chờ duyệt!");

            var token = CreateToken(user);

            string displayName = "User";
            if (user.Role == 3) displayName = user.CustomerProfile?.FullName ?? "Khách hàng";
            else if (user.Role == 2) displayName = user.BusinessProfile?.BusinessName ?? "Doanh nghiệp";

            return new LoginResponseDTO
            {
                Token = token,
                Id = user.Id,
                Email = user.Email,
                Role = user.Role,
                CustomerId = user.Role == 3 ? (user.CustomerProfile?.Id ?? 0) : 0,
                BusinessId = user.Role == 2 ? (user.BusinessProfile?.Id ?? 0) : 0, 
                FullName = displayName
            };
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var keyStr = _config.GetSection("AppSettings:Token").Value;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyStr!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512Signature);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.Now.AddDays(7),
                SigningCredentials = creds
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }
        // logout 
        public async Task LogoutAsync(int userId)
        {
            try
            {
                var user = await _uow.Users.GetByIdAsync(userId);
                if (user != null)
                {
                    user.Status = 1;
                    await _uow.CompleteAsync();

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Logout Error]: {ex.Message}");
            }
        }
        // id user
        public async Task<object> GetUserProfileAsync(int userId)
        {
            var user = await _uow.Users.GetByIdAsync(userId);

            if (user == null) throw new Exception("Không tìm thấy người dùng!");

            return new
            {
                Id = user.Id,
                Email = user.Email,
                Phone = user.Phone,
                FullName = user.Role == 3
                    ? user.CustomerProfile?.FullName
                    : user.BusinessProfile?.BusinessName ?? "Người dùng Local Tourism",

                Avatar = user.Role == 3
                    ? user.CustomerProfile?.Avatar
                    : user.BusinessProfile?.BusinessAvatar ?? ""
            };
        }
        public async Task<bool> ForgotPasswordAsync(ForgotPasswordRequestDto dto)
        {
            var user = await _uow.Users.GetByEmail(dto.Email);
            if (user == null) return true;

            // Xóa OTP cũ
            var oldTokens = await _uow.PasswordResetToken.GetUnusedByUserIdAsync(user.Id);
            _uow.PasswordResetToken.RemoveRange(oldTokens);

            var otp = new Random().Next(100000, 999999).ToString();

            await _uow.PasswordResetToken.AddAsync(new PasswordResetToken
            {
                UserId = user.Id,
                OtpCode = otp,
                ResetToken = string.Empty,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false
            });

            await _uow.CompleteAsync();
            await _mailService.SendOtpEmailAsync(dto.Email, otp);

            return true;
        }

        public async Task<string?> VerifyOtpAsync(VerifyOtpDto dto)
        {
            var user = await _uow.Users.GetByEmail(dto.Email);
            if (user == null) return null;

            var record = await _uow.PasswordResetToken
                .GetValidOtpAsync(user.Id, dto.OtpCode);
            if (record == null) return null;

            record.ResetToken = Guid.NewGuid().ToString("N");
            record.ExpiresAt = DateTime.UtcNow.AddMinutes(15);

            await _uow.CompleteAsync();

            return record.ResetToken;
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            var record = await _uow.PasswordResetToken
                .GetValidResetTokenAsync(dto.ResetToken);
            if (record == null) return false;

            record.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            record.IsUsed = true;

            await _uow.CompleteAsync();
            return true;
        }
    }
}