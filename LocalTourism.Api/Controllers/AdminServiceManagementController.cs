using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminServiceManagementController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public AdminServiceManagementController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet("statistics")]
        public async Task<IActionResult> GetStats()
        {
            try
            {
                var results = await _unitOfWork.ServicesManagements.GetAllBusinessStatsAsync();

                return Ok(new
                {
                    success = true,
                    message = "Thành công",
                    data = results
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpGet("business/{id}")]
        public async Task<IActionResult> GetDetail(int id)
        {
            try
            {
                var result = await _unitOfWork.ServicesManagements.GetBusinessServiceDetailAsync(id);

                if (result == null)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Không tìm thấy doanh nghiệp"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Thành công",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpPut("toggle-service/{id}")]
        public async Task<IActionResult> ToggleService(int id)
        {
            try
            {
                var success = await _unitOfWork.ServicesManagements.ToggleServiceStatusAsync(id);

                if (!success)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Không tìm thấy dịch vụ hoặc lỗi cập nhật"
                    });
                }

                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Đã cập nhật trạng thái dịch vụ thành công"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpPut("toggle-option/{id}")]
        public async Task<IActionResult> ToggleOption(int id)
        {
            try
            {
                var success = await _unitOfWork.ServicesManagements.ToggleOptionStatusAsync(id);

                if (!success)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Không tìm thấy tùy chọn hoặc lỗi cập nhật"
                    });
                }

                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Đã cập nhật trạng thái tùy chọn thành công"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpGet("service/{serviceId}/options")]
        public async Task<IActionResult> GetOptionsByServiceId(int serviceId)
        {
            try
            {
                var options = await _unitOfWork.ServicesManagements.GetOptionsByServiceIdAsync(serviceId);

                if (options == null || !options.Any())
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Không tìm thấy option nào cho dịch vụ này"
                    });
                }

                return Ok(new
                {
                    success = true,
                    message = "Thành công",
                    data = options
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpDelete("service/{serviceId}/soft-delete")]
        public async Task<IActionResult> SoftDeleteService(int serviceId)
        {
            try
            {
                var result = await _unitOfWork.ServicesManagements.SoftDeleteServiceAsync(serviceId);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Không tìm thấy dịch vụ"
                    });
                }

                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Xóa mềm dịch vụ thành công"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpGet("blocked")]
        public async Task<IActionResult> GetBlockedServices()
        {
            try
            {
                var result = await _unitOfWork.ServicesManagements.GetBlockedServicesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Lấy danh sách dịch vụ bị khóa thành công",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpPut("unlock/{serviceId}")]
        public async Task<IActionResult> UnlockService(int serviceId)
        {
            try
            {
                var result = await _unitOfWork.ServicesManagements.UnlockServiceAsync(serviceId);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Không tìm thấy dịch vụ"
                    });
                }

                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Mở khóa dịch vụ thành công"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpGet("rejected")]
        public async Task<IActionResult> GetRejectedServices()
        {
            try
            {
                var result = await _unitOfWork.ServicesManagements.GetRejectedServicesAsync();

                return Ok(new
                {
                    success = true,
                    message = "Lấy danh sách dịch vụ bị từ chối thành công",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpPut("restore-rejected/{serviceId}")]
        public async Task<IActionResult> RestoreRejectedService(int serviceId)
        {
            try
            {
                var result = await _unitOfWork.ServicesManagements.RestoreRejectedServiceAsync(serviceId);

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Không tìm thấy dịch vụ bị từ chối"
                    });
                }

                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Đã khôi phục dịch vụ về trạng thái chờ duyệt"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpGet("pending-update-requests")]
        public async Task<IActionResult> GetPendingUpdateRequests()
        {
            try
            {
                var result = await _unitOfWork.ServicesManagements.GetPendingUpdateRequestsAsync();

                return Ok(new
                {
                    success = true,
                    message = "Lấy danh sách yêu cầu cập nhật đang chờ duyệt thành công",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpGet("rejected-update-requests")]
        public async Task<IActionResult> GetRejectedUpdateRequests()
        {
            try
            {
                var result = await _unitOfWork.ServicesManagements.GetRejectedUpdateRequestsAsync();

                return Ok(new
                {
                    success = true,
                    message = "Lấy danh sách yêu cầu cập nhật bị từ chối thành công",
                    data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi server",
                    error = ex.Message
                });
            }
        }

        [HttpPut("approve-update/{requestId}")]
        public async Task<IActionResult> ApproveUpdateRequest(int requestId)
        {
            try
            {
                const int adminId = 1;

                var result = await _unitOfWork.ServicesManagements.ApproveUpdateRequestAsync(
                    requestId,
                    adminId
                );

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Không tìm thấy yêu cầu cập nhật đang chờ duyệt"
                    });
                }

                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Yêu cầu cập nhật dịch vụ đã được duyệt thành công"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi khi duyệt yêu cầu cập nhật dịch vụ",
                    error = ex.Message
                });
            }
        }

        [HttpPut("reject-update/{requestId}")]
        public async Task<IActionResult> RejectUpdateRequest(int requestId)
        {
            try
            {
                const int adminId = 1;

                var result = await _unitOfWork.ServicesManagements.RejectUpdateRequestAsync(
                    requestId,
                    adminId
                );

                if (!result)
                {
                    return NotFound(new
                    {
                        success = false,
                        message = "Không tìm thấy yêu cầu cập nhật đang chờ duyệt"
                    });
                }

                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Yêu cầu cập nhật dịch vụ đã bị từ chối"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi khi từ chối yêu cầu cập nhật dịch vụ",
                    error = ex.Message
                });
            }
        }
        [HttpGet("deleted")]
        public async Task<IActionResult> GetDeletedServices()
        {
            var result = await _unitOfWork.ServicesManagements.GetBlockedServicesAsync();

            return Ok(new
            {
                success = true,
                message = "Lấy danh sách dịch vụ đã xóa thành công",
                data = result
            });
        }
    }
}