using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.DTOs.Admin
{
    
        public class ChatDashboardStatsDTO
        {
            public int TotalRooms { get; set; }
            public int ActiveRooms { get; set; }
            public int LockedRooms { get; set; }
            public int TotalMessagesCount { get; set; }  
            public int NewRoomsToday { get; set; }
            public int RoomsWithActivity { get; set; }
        }

        public class RoomChatAdminDTO
        {
            public int RoomId { get; set; }
            public int User1Id { get; set; }
            public string User1Name { get; set; } = null!;
            public int User2Id { get; set; }
            public string User2Name { get; set; } = null!;
            public int MessageCount { get; set; }            // chỉ đếm
            public DateTime CreatedAt { get; set; }
            public DateTime? LastActivityAt { get; set; }    // thời điểm, không nội dung
            public bool IsActive { get; set; }               // false = đang bị khóa
            public string? LockNote { get; set; }            // lưu ở UpdatedBy
            public DateTime? LockedAt { get; set; }          // lưu ở UpdatedAt
        }

        public class ChatActivityDTO
        {
            public DateTime Date { get; set; }
            public int NewRooms { get; set; }
            public int MessagesSent { get; set; }            // tổng đếm, không nội dung
            public int ActiveRooms { get; set; }
        }

        public class LockRoomRequest
        {
            public string Reason { get; set; } = null!;
            public string AdminName { get; set; } = null!;
        }
    

    
}
