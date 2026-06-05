using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.DTOs.Chat
{
    public class ChatMessageDTO
    {
        public int Id { get; set; }
        public int RoomId { get; set; }
        public int SenderId { get; set; }
        public string Content { get; set; } = null!;
        public string? ImageUrl { get; set; }
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
    }
}
