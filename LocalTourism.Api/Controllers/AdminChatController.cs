using LocalTourism.Application.Interfaces;
using LocalTourism.Domain.DTOs.Admin;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.Api.Controllers.Admin
{
    [Route("api/[controller]")]
    [ApiController]
  //  [Authorize(Roles = "Admin")]
    public class AdminChatController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminChatController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        //dashboard
        [HttpGet("dashboard")]
        public async Task<IActionResult> GetDashboard()
        {
            var stats = await _unitOfWork.AdminChats.GetDashboardStatsAsync();
            return Ok(stats);
        }

        /// GET api/admin/chat/rooms?page=1&pageSize=20&search=abc
        [HttpGet("rooms")]
        public async Task<IActionResult> GetRooms(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? search = null)
        {
            if (page < 1 || pageSize is < 1 or > 100)
                return BadRequest("Tham số phân trang không hợp lệ.");

            var (items, total) = await _unitOfWork.AdminChats.GetAllRoomsAsync(page, pageSize, search);

            return Ok(new
            {
                TotalCount = total,
                TotalPages = (int)Math.Ceiling(total / (double)pageSize),
                CurrentPage = page,
                PageSize = pageSize,
                Items = items
            });
        }

        /// GET api/admin/chat/rooms/{roomId}
        [HttpGet("rooms/{roomId:int}")]
        public async Task<IActionResult> GetRoomDetail(int roomId)
        {
            var room = await _unitOfWork.AdminChats.GetRoomDetailAsync(roomId);
            if (room == null) return NotFound("Không tìm thấy phòng chat.");
            return Ok(room);
        }

        /// PATCH api/admin/chat/rooms/{roomId}/lock
        [HttpPatch("rooms/{roomId:int}/lock")]
        public async Task<IActionResult> LockRoom(int roomId, [FromBody] LockRoomRequest request)
        {
            if (string.IsNullOrWhiteSpace(request?.Reason))
                return BadRequest("Phải cung cấp lý do khóa phòng.");

            if (string.IsNullOrWhiteSpace(request.AdminName))
                return BadRequest("Phải cung cấp tên admin.");

            var success = await _unitOfWork.AdminChats.LockRoomAsync(roomId, request.Reason, request.AdminName);
            if (!success) return NotFound("Không tìm thấy phòng chat.");

            await _unitOfWork.CompleteAsync();
            return Ok(new { message = "Đã khóa phòng chat thành công." });
        }

        /// PATCH api/admin/chat/rooms/{roomId}/unlock
        [HttpPatch("rooms/{roomId:int}/unlock")]
        public async Task<IActionResult> UnlockRoom(int roomId, [FromBody] string adminName)
        {
            if (string.IsNullOrWhiteSpace(adminName))
                return BadRequest("Phải cung cấp tên admin.");

            var success = await _unitOfWork.AdminChats.UnlockRoomAsync(roomId, adminName);
            if (!success) return NotFound("Không tìm thấy phòng chat.");

            await _unitOfWork.CompleteAsync();
            return Ok(new { message = "Đã mở khóa phòng chat thành công." });
        }

        /// DELETE api/admin/chat/rooms/{roomId}
        [HttpDelete("rooms/{roomId:int}")]
        public async Task<IActionResult> DeleteRoom(int roomId)
        {
            var success = await _unitOfWork.AdminChats.DeleteRoomAsync(roomId);
            if (!success) return NotFound("Không tìm thấy phòng chat.");

            await _unitOfWork.CompleteAsync();
            return Ok(new { message = "Đã xóa phòng chat thành công." });
        }

        /// GET api/admin/chat/activity?from=2025-01-01&to=2025-01-31
        [HttpGet("activity")]
        public async Task<IActionResult> GetActivity(
            [FromQuery] DateTime from,
            [FromQuery] DateTime to)
        {
            if (from > to)
                return BadRequest("Ngày bắt đầu phải trước ngày kết thúc.");

            if ((to - from).TotalDays > 90)
                return BadRequest("Khoảng thời gian tối đa là 90 ngày.");

            var stats = await _unitOfWork.AdminChats.GetActivityStatsAsync(from, to);
            return Ok(stats);
        }
    }
}