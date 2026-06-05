using LocalTourism.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Entities
{
    public class PasswordResetToken : BaseEntity
    {
        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;
        public string OtpCode { get; set; } = null!;      // mã 6 số
        public string ResetToken { get; set; } = null!;   // token sau khi OTP đúng
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;
    }
}
