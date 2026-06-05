using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Infrastructure.Repositories
{
    public class PasswordResetTokenRepository : IPasswordResetTokenRepository
    {
        private readonly AppDbContext _context;

        public PasswordResetTokenRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(PasswordResetToken token)
            => await _context.PasswordResetTokens.AddAsync(token);

        public async Task<List<PasswordResetToken>> GetUnusedByUserIdAsync(int userId)
            => await _context.PasswordResetTokens
                .Where(t => t.UserId == userId && !t.IsUsed)
                .ToListAsync();

        public async Task<PasswordResetToken?> GetValidOtpAsync(int userId, string otpCode)
            => await _context.PasswordResetTokens
                .FirstOrDefaultAsync(t => t.UserId == userId
                                       && t.OtpCode == otpCode
                                       && !t.IsUsed
                                       && t.ExpiresAt > DateTime.UtcNow);

        public async Task<PasswordResetToken?> GetValidResetTokenAsync(string resetToken)
            => await _context.PasswordResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.ResetToken == resetToken
                                       && !t.IsUsed
                                       && t.ExpiresAt > DateTime.UtcNow);

        public void RemoveRange(List<PasswordResetToken> tokens)
            => _context.PasswordResetTokens.RemoveRange(tokens);
    }
}
