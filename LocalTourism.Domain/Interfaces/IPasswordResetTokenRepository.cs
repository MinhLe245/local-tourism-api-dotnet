using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Interfaces
{
    public interface IPasswordResetTokenRepository
    {
        Task AddAsync(PasswordResetToken token);
        Task<List<PasswordResetToken>> GetUnusedByUserIdAsync(int userId);
        Task<PasswordResetToken?> GetValidOtpAsync(int userId, string otpCode);
        Task<PasswordResetToken?> GetValidResetTokenAsync(string resetToken);
        void RemoveRange(List<PasswordResetToken> tokens);
    }
}
