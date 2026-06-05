using LocalTourism.Domain.DTOs.Chat;
using LocalTourism.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Interfaces
{
    public interface IChatRepository
    {
        Task<RoomChat> GetOrCreateRoomChatAsync(int user1Id, int user2Id);
        Task<List<ChatMessage>> GetMessagesByRoomAsync(int roomId);
        Task AddMessageAsync(ChatMessage message);
        Task<List<RoomChat>> GetUserRoomsAsync(int userId);
    }
}