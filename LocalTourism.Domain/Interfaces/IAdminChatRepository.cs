using LocalTourism.Domain.DTOs.Admin;

namespace LocalTourism.Domain.Interfaces
{
    public interface IAdminChatRepository
    {
        Task<ChatDashboardStatsDTO> GetDashboardStatsAsync();
        Task<(IEnumerable<RoomChatAdminDTO> Items, int TotalCount)> GetAllRoomsAsync(int page, int pageSize, string? search);
        Task<RoomChatAdminDTO?> GetRoomDetailAsync(int roomId);
        Task<bool> LockRoomAsync(int roomId, string reason, string adminName);
        Task<bool> UnlockRoomAsync(int roomId, string adminName);
        Task<bool> DeleteRoomAsync(int roomId);
        Task<IEnumerable<ChatActivityDTO>> GetActivityStatsAsync(DateTime from, DateTime to);
    }
}