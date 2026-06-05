using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class ChatRepository : IChatRepository
    {
        private readonly AppDbContext _context;

        public ChatRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<RoomChat> GetOrCreateRoomChatAsync(int user1Id, int user2Id)
        {
            var room = await _context.RoomChats
                .Include(r => r.User1).ThenInclude(u => u.CustomerProfile)
                .Include(r => r.User1).ThenInclude(u => u.BusinessProfile)
                .Include(r => r.User2).ThenInclude(u => u.CustomerProfile)
                .Include(r => r.User2).ThenInclude(u => u.BusinessProfile)
                .FirstOrDefaultAsync(r =>
                    (r.User1Id == user1Id && r.User2Id == user2Id) ||
                    (r.User1Id == user2Id && r.User2Id == user1Id));

            if (room != null) return room;

            var newRoom = new RoomChat
            {
                User1Id = user1Id,
                User2Id = user2Id
            };

            
            await _context.RoomChats.AddAsync(newRoom);
            newRoom.User1 = await _context.Users
                .Include(u => u.CustomerProfile)
                .Include(u => u.BusinessProfile)
                .FirstOrDefaultAsync(u => u.Id == user1Id);

            newRoom.User2 = await _context.Users
                .Include(u => u.CustomerProfile)
                .Include(u => u.BusinessProfile)
                .FirstOrDefaultAsync(u => u.Id == user2Id);

            return newRoom;
        }
        public async Task<List<ChatMessage>> GetMessagesByRoomAsync(int roomId)
        {
            return await _context.ChatMessages
                .Where(m => m.RoomId == roomId)
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        public async Task AddMessageAsync(ChatMessage message)
        {
            await _context.ChatMessages.AddAsync(message);
        }

        public async Task<List<RoomChat>> GetUserRoomsAsync(int userId)
        {
            return await _context.RoomChats
                .Include(r => r.User1)
                    .ThenInclude(u => u.CustomerProfile)
                .Include(r => r.User1)
                    .ThenInclude(u => u.BusinessProfile)
                .Include(r => r.User2)
                    .ThenInclude(u => u.CustomerProfile)
                .Include(r => r.User2)
                    .ThenInclude(u => u.BusinessProfile)
                .Include(r => r.ChatMessages) 
                .Where(r => r.User1Id == userId || r.User2Id == userId)
                .AsNoTracking()
                .ToListAsync();
        }
        // lay user 
    }
}