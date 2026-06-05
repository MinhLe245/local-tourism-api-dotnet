using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Entities
{
    public class PostLike
    {
        public int UserId { get; set; }
        public int PostId { get; set; }

        // noi vs user va post 
        public virtual Post Posts { get; set; } = null!;
        public virtual User User { get; set; } = null!;

        // ngay like
        public DateTime CreateAt { get; set; } = DateTime.UtcNow;
    }
}
