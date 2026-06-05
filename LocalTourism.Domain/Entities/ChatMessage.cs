using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Entities
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int SenderId { get; set; } 

        public string Content { get; set; } = null!;
        public string? ImageUrl { get; set; }


        public bool IsRead { get; set; } = false;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public virtual RoomChat Room { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
