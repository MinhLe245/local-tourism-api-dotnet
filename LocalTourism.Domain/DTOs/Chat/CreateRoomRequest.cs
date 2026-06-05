using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.DTOs.Chat
{
    public class CreateRoomRequest
    {
        public int User1Id { get; set; }
        public int User2Id { get; set; }
    }
}
