using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.DTOs.Chat
{
    public class RoomChatDTO
    {
        public int RoomId { get; set; }
        public int User1Id { get; set; }
        public int User2Id { get; set; }
        public string OtherUserName { get; set; } = null!;
        public string? OtherUserAvatar { get; set; }

        public ChatMessageDTO? LastMessage { get; set; }
    }
}
