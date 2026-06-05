using LocalTourism.Domain.DTOs.Admin;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class AdminChatRepository : IAdminChatRepository
    {
        private readonly AppDbContext _context;

        public AdminChatRepository(AppDbContext context)
        {
            _context = context;
        }

        private static string ResolveUserName(Domain.Entities.User? user)
            => user?.CustomerProfile?.FullName
               ?? user?.BusinessProfile?.BusinessName
               ?? user?.Email
               ?? "Ẩn danh";

        public async Task<ChatDashboardStatsDTO> GetDashboardStatsAsync()
        {
            var sevenDaysAgo = DateTime.Now.AddDays(-7);
            var today = DateTime.Now.Date;

            return new ChatDashboardStatsDTO
            {
                TotalRooms = await _context.RoomChats
                    .CountAsync(r => !r.IsDeleted),

                ActiveRooms = await _context.RoomChats
                    .CountAsync(r => !r.IsDeleted && r.IsActive),

                LockedRooms = await _context.RoomChats
                    .CountAsync(r => !r.IsDeleted && !r.IsActive),

                // Chỉ đếm tổng — tuyệt đối không đọc nội dung
                TotalMessagesCount = await _context.ChatMessages
                    .CountAsync(m => !m.Room.IsDeleted),

                NewRoomsToday = await _context.RoomChats
                    .CountAsync(r => !r.IsDeleted && r.CreatedAt.Date == today),

                RoomsWithActivity = await _context.RoomChats
                    .CountAsync(r => !r.IsDeleted
                                  && r.IsActive
                                  && r.ChatMessages.Any(m => m.SentAt >= sevenDaysAgo))
            };
        }

        public async Task<(IEnumerable<RoomChatAdminDTO> Items, int TotalCount)> GetAllRoomsAsync(
            int page, int pageSize, string? search)
        {
            var query = _context.RoomChats
                .Where(r => !r.IsDeleted)
                .Include(r => r.User1).ThenInclude(u => u!.CustomerProfile)
                .Include(r => r.User1).ThenInclude(u => u!.BusinessProfile)
                .Include(r => r.User2).ThenInclude(u => u!.CustomerProfile)
                .Include(r => r.User2).ThenInclude(u => u!.BusinessProfile)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                var s = search.Trim().ToLower();
                query = query.Where(r =>
                    (r.User1!.CustomerProfile != null && r.User1.CustomerProfile.FullName!.ToLower().Contains(s)) ||
                    (r.User1!.BusinessProfile != null && r.User1.BusinessProfile.BusinessName!.ToLower().Contains(s)) ||
                    (r.User2!.CustomerProfile != null && r.User2.CustomerProfile.FullName!.ToLower().Contains(s)) ||
                    (r.User2!.BusinessProfile != null && r.User2.BusinessProfile.BusinessName!.ToLower().Contains(s)));
            }

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderByDescending(r => r.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(r => new RoomChatAdminDTO
                {
                    RoomId = r.Id,
                    User1Id = r.User1Id,
                    User1Name = r.User1!.CustomerProfile!.FullName
                                     ?? r.User1.BusinessProfile!.BusinessName
                                     ?? r.User1.Email ?? "Ẩn danh",
                    User2Id = r.User2Id,
                    User2Name = r.User2!.CustomerProfile!.FullName
                                     ?? r.User2.BusinessProfile!.BusinessName
                                     ?? r.User2.Email ?? "Ẩn danh",
                    MessageCount = r.ChatMessages.Count,    // chỉ đếm
                    CreatedAt = r.CreatedAt,
                    LastActivityAt = r.ChatMessages
                        .OrderByDescending(m => m.SentAt)
                        .Select(m => (DateTime?)m.SentAt)
                        .FirstOrDefault(),
                    IsActive = r.IsActive,
                    LockNote = !r.IsActive ? r.UpdatedBy : null,
                    LockedAt = !r.IsActive ? r.UpdatedAt : null
                })
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<RoomChatAdminDTO?> GetRoomDetailAsync(int roomId)
        {
            var r = await _context.RoomChats
                .Where(x => x.Id == roomId && !x.IsDeleted)
                .Include(x => x.User1).ThenInclude(u => u!.CustomerProfile)
                .Include(x => x.User1).ThenInclude(u => u!.BusinessProfile)
                .Include(x => x.User2).ThenInclude(u => u!.CustomerProfile)
                .Include(x => x.User2).ThenInclude(u => u!.BusinessProfile)
                .FirstOrDefaultAsync();

            if (r == null) return null;

            return new RoomChatAdminDTO
            {
                RoomId = r.Id,
                User1Id = r.User1Id,
                User1Name = ResolveUserName(r.User1),
                User2Id = r.User2Id,
                User2Name = ResolveUserName(r.User2),
                MessageCount = await _context.ChatMessages
                                     .CountAsync(m => m.RoomId == roomId),
                CreatedAt = r.CreatedAt,
                LastActivityAt = await _context.ChatMessages
                    .Where(m => m.RoomId == roomId)
                    .OrderByDescending(m => m.SentAt)
                    .Select(m => (DateTime?)m.SentAt)
                    .FirstOrDefaultAsync(),
                IsActive = r.IsActive,
                LockNote = !r.IsActive ? r.UpdatedBy : null,
                LockedAt = !r.IsActive ? r.UpdatedAt : null
            };
        }

        public async Task<bool> LockRoomAsync(int roomId, string reason, string adminName)
        {
            var room = await _context.RoomChats
                .FirstOrDefaultAsync(r => r.Id == roomId && !r.IsDeleted);
            if (room == null) return false;

            room.IsActive = false;
            room.UpdatedAt = DateTime.Now;
            // Lưu "adminName: reason" vào UpdatedBy để tra cứu sau
            room.UpdatedBy = $"[LOCKED by {adminName}]: {reason}";
            return true;
        }

        public async Task<bool> UnlockRoomAsync(int roomId, string adminName)
        {
            var room = await _context.RoomChats
                .FirstOrDefaultAsync(r => r.Id == roomId && !r.IsDeleted);
            if (room == null) return false;

            room.IsActive = true;
            room.UpdatedAt = DateTime.Now;
            room.UpdatedBy = $"[UNLOCKED by {adminName}]";
            return true;
        }

        public async Task<bool> DeleteRoomAsync(int roomId)
        {
            var room = await _context.RoomChats
                .FirstOrDefaultAsync(r => r.Id == roomId && !r.IsDeleted);
            if (room == null) return false;

            // Xóa mềm — dữ liệu vẫn còn trong DB
            room.IsDeleted = true;
            room.UpdatedAt = DateTime.Now;
            return true;
        }

        public async Task<IEnumerable<ChatActivityDTO>> GetActivityStatsAsync(
            DateTime from, DateTime to)
        {
            var messageStats = await _context.ChatMessages
                .Where(m => !m.Room.IsDeleted
                         && m.SentAt.Date >= from.Date
                         && m.SentAt.Date <= to.Date)
                .GroupBy(m => m.SentAt.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            var roomStats = await _context.RoomChats
                .Where(r => !r.IsDeleted
                         && r.CreatedAt.Date >= from.Date
                         && r.CreatedAt.Date <= to.Date)
                .GroupBy(r => r.CreatedAt.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            var activeRoomStats = await _context.ChatMessages
                .Where(m => !m.Room.IsDeleted
                         && m.SentAt.Date >= from.Date
                         && m.SentAt.Date <= to.Date)
                .Select(m => new { m.SentAt.Date, m.RoomId })
                .Distinct()
                .GroupBy(x => x.Date)
                .Select(g => new { Date = g.Key, Count = g.Count() })
                .ToListAsync();

            return Enumerable
                .Range(0, (to.Date - from.Date).Days + 1)
                .Select(i => from.Date.AddDays(i))
                .Select(date => new ChatActivityDTO
                {
                    Date = date,
                    NewRooms = roomStats.FirstOrDefault(r => r.Date == date)?.Count ?? 0,
                    MessagesSent = messageStats.FirstOrDefault(m => m.Date == date)?.Count ?? 0,
                    ActiveRooms = activeRoomStats.FirstOrDefault(a => a.Date == date)?.Count ?? 0
                });
        }
    }
}