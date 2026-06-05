using LocalTourism.Domain.DTOs.Chat;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Api.Hubs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly IChatRepository _chatRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IHubContext<ChatHub> _hubContext;

        public ChatController(
            IChatRepository chatRepository,
            IUnitOfWork unitOfWork,
            IHubContext<ChatHub> hubContext)
        {
            _chatRepository = chatRepository;
            _unitOfWork = unitOfWork;
            _hubContext = hubContext;
        }

        // POST api/chat/room
        [HttpPost("room")]
        public async Task<IActionResult> GetRoom([FromBody] CreateRoomRequest request)
        {
            try
            {
                var room = await _chatRepository.GetOrCreateRoomChatAsync(request.User1Id, request.User2Id);
                await _unitOfWork.CompleteAsync();

                var otherUser = (room.User1Id == request.User1Id) ? room.User2 : room.User1;

                if (otherUser == null)
                    return NotFound("Không tìm thấy thông tin người dùng đối diện.");

                string name = otherUser.CustomerProfile?.FullName
                              ?? otherUser.BusinessProfile?.BusinessName
                              ?? otherUser.Email
                              ?? "Người dùng ẩn danh";

                string? avatar = otherUser.CustomerProfile?.Avatar
                                 ?? otherUser.BusinessProfile?.BusinessAvatar;

                var response = new RoomChatDTO
                {
                    RoomId = room.Id,
                    User1Id = room.User1Id,
                    User2Id = room.User2Id,
                    OtherUserName = name,
                    OtherUserAvatar = avatar
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi GetRoom: {ex.Message} | {ex.InnerException?.Message}");
            }
        }

        // POST api/chat/message
        [HttpPost("message")]
        public async Task<IActionResult> SendMessage([FromBody] ChatMessageDTO request)
        {
            try
            {
                if (request == null)
                    return BadRequest("Dữ liệu tin nhắn không hợp lệ.");

                var messageEntity = new ChatMessage
                {
                    RoomId = request.RoomId,
                    SenderId = request.SenderId,
                    Content = request.Content ?? "",
                    ImageUrl = request.ImageUrl,
                    SentAt = DateTime.UtcNow,
                    IsRead = false
                };

                await _chatRepository.AddMessageAsync(messageEntity);
                await _unitOfWork.CompleteAsync();

                request.Id = messageEntity.Id;
                request.SentAt = messageEntity.SentAt;

                // Broadcast tin nhắn đến tất cả client đang ở trong room này
                await _hubContext.Clients
                    .Group(request.RoomId.ToString())
                    .SendAsync("ReceiveMessage", request);

                return Ok(request);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi SendMessage: {ex.Message}");
            }
        }

        // GET api/chat/room/{roomId}/messages
        [HttpGet("room/{roomId}/messages")]
        public async Task<IActionResult> GetHistory(int roomId)
        {
            var messages = await _chatRepository.GetMessagesByRoomAsync(roomId);

            var result = messages
                .Select(m => new ChatMessageDTO
                {
                    Id = m.Id,
                    RoomId = m.RoomId,
                    SenderId = m.SenderId,
                    Content = m.Content,
                    ImageUrl = m.ImageUrl,
                    SentAt = m.SentAt,
                    IsRead = m.IsRead
                })
                .OrderBy(m => m.SentAt);

            return Ok(result);
        }

        // GET api/chat/my-rooms/{userId}
        [HttpGet("my-rooms/{userId}")]
        public async Task<IActionResult> GetMyRooms(int userId)
        {
            try
            {
                var rooms = await _chatRepository.GetUserRoomsAsync(userId);

                var result = rooms.Select(r =>
                {
                    var otherUser = (r.User1Id == userId) ? r.User2 : r.User1;

                    var lastMsgEntity = r.ChatMessages
                        .OrderByDescending(m => m.SentAt)
                        .FirstOrDefault();

                    return new RoomChatDTO
                    {
                        RoomId = r.Id,
                        User1Id = r.User1Id,
                        User2Id = r.User2Id,
                        OtherUserName = otherUser?.CustomerProfile?.FullName
                                        ?? otherUser?.BusinessProfile?.BusinessName
                                        ?? otherUser?.Email
                                        ?? "Người dùng ẩn danh",
                        OtherUserAvatar = otherUser?.CustomerProfile?.Avatar
                                         ?? otherUser?.BusinessProfile?.BusinessAvatar,
                        LastMessage = lastMsgEntity == null ? null : new ChatMessageDTO
                        {
                            Id = lastMsgEntity.Id,
                            Content = lastMsgEntity.Content,
                            SentAt = lastMsgEntity.SentAt
                        }
                    };
                }).ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Lỗi: {ex.Message}");
            }
        }

       
    }
}