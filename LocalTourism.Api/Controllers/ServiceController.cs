using AutoMapper;
using LocalTourism.Application.DTOs;
using LocalTourism.Domain.DTOs.Service;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController : ControllerBase
    {
        private readonly IServiceRepository _serviceRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ServicesController(IServiceRepository serviceRepo, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _serviceRepo = serviceRepo;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        [HttpGet("business/{businessId}")]
        public async Task<IActionResult> GetServicesByBusiness(int businessId)
        {
            try
            {
                var services = await _serviceRepo.GetByBusinessIdAsync(businessId);

                if (services == null) services = new List<Service>();

                var activeServices = services.Where(s => s.Status == 1).ToList();

                return Ok(activeServices);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Đã xảy ra lỗi hệ thống", error = ex.Message });
            }
        }

        [HttpGet("business/{businessId}/pending")]
        public async Task<IActionResult> GetPendingServicesByBusiness(int businessId)
        {
            try
            {
                var services = await _serviceRepo.GetByBusinessIdPendingAsync(businessId);

                return Ok(services ?? new List<Service>());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Đã xảy ra lỗi hệ thống", error = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateServiceDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var category = await _unitOfWork.ServiceCategories.GetByIdAsync(dto.ServiceCategoryId);
                if (category == null)
                {
                    return BadRequest("Loại dịch vụ (Category) không hợp lệ.");
                }

                var service = _mapper.Map<Service>(dto);

                service.Status = 0;
                service.IsDeleted = false;
                service.CreatedAt = DateTime.Now;

                await _serviceRepo.AddAsync(service);
                await _unitOfWork.CompleteAsync();

                var resultDTO = _mapper.Map<ServiceDTO>(service);

                resultDTO.IsBookingEnabled = category.IsBookingEnabled;

                return CreatedAtAction(nameof(GetById), new { id = service.Id }, resultDTO);
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                return StatusCode(500, $"Lỗi hệ thống: {innerMessage}");
            }
        }
        // Lấy danh sách dịch vụ bị từ chối (status = 2)
        [HttpGet("rejected-services")]
        public async Task<ActionResult<IEnumerable<ServiceDTO>>> GetRejectedServices()
        {
            try
            {
                var services = await _serviceRepo.GetRejectedServicesAsync(includeDeleted: false);

                if (services == null || !services.Any())
                    return Ok(new List<ServiceDTO>());

                var resultDTO = _mapper.Map<IEnumerable<ServiceDTO>>(services);

                return Ok(resultDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi hệ thống.", details = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var services = await _unitOfWork.Services.GetAllAsync(includeDeleted: false);

            var serviceDTOs = services.Select(s => new ServiceDTO
            {
                Id = s.Id,
                Name = s.Name,
                BusinessId = s.BusinessId,
                Address = s.Address,
                PaymentMethod = s.PaymentMethod,
                CategoryId = s.ServiceCategoryId,
                Image = s.Image,
                VideoUrl = s.VideoUrl,
                Description = s.Description,
                CategoryName = s.ServiceCategory?.CategoryName ?? "Chưa có loại",
                BusinessName = s.BusinessProfile?.BusinessName ?? "N/A"
            }).ToList();

            return Ok(serviceDTOs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var service = await _serviceRepo.GetByIdAsync(id);
            if (service == null || service.IsDeleted)
                return NotFound("Không tìm thấy dịch vụ.");

            return Ok(_mapper.Map<ServiceDTO>(service));
        }

        // Business cập nhật dịch vụ:
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateServiceRequestDTO dto)
        {
            try
            {
                var serviceInDb = await _serviceRepo.GetByIdAsync(id);

                if (serviceInDb == null || serviceInDb.IsDeleted)
                    return NotFound(new { success = false, message = "Dịch vụ không tồn tại." });

                var updateRequest = new ServiceUpdateRequest
                {
                    ServiceId = serviceInDb.Id,
                    BusinessId = serviceInDb.BusinessId,

                    Name = dto.Name,
                    Description = dto.Description,
                    Address = dto.Address,
                    ImageUrl = dto.ImageUrl,
                    VideoUrl = dto.VideoUrl,
                    PaymentMethod = dto.PaymentMethod,

                    Status = 0,
                    CreatedAt = DateTime.Now
                };

                await _serviceRepo.AddUpdateRequestAsync(updateRequest);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Thông tin cập nhật đã được gửi và đang chờ Admin duyệt."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Lỗi khi gửi yêu cầu cập nhật dịch vụ.",
                    error = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        [HttpGet("business/{businessId}/rejected")]
        public async Task<IActionResult> GetRejectedServicesByBusinessId(int businessId)
        {
            var services = await _serviceRepo
                .GetRejectedServicesByBusinessIdAsync(businessId);

            return Ok(services);
        }

        [HttpPut("approve/{id}")]
        public async Task<IActionResult> ApproveService(int id)
        {
            try
            {
                await _serviceRepo.UpdateStatusSpendingAsync(id);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = $"Dịch vụ ID {id} đã được duyệt thành công!"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Đã xảy ra lỗi trong quá trình duyệt dịch vụ.",
                    error = ex.Message
                });
            }
        }

        // Từ chối dịch vụ tạo mới
        [HttpPut("reject/{id}")]
        public async Task<IActionResult> RejectService(int id)
        {
            try
            {
                await _serviceRepo.RejectServiceAsync(id);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = $"Dịch vụ ID {id} đã bị từ chối."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Đã xảy ra lỗi trong quá trình từ chối dịch vụ.",
                    error = ex.Message
                });
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _serviceRepo.SoftDeleteAsync(id);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Đã xóa dịch vụ thành công."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // Lấy tất cả dịch vụ đang chờ duyệt tạo mới
        [HttpGet("pending-services")]
        public async Task<ActionResult<IEnumerable<ServiceDTO>>> GetPendingServices()
        {
            try
            {
                var services = await _serviceRepo.GetAllIsActiveAsync(includeDeleted: false);

                if (services == null || !services.Any())
                {
                    return NotFound(new { message = "Không có dịch vụ nào đang chờ duyệt." });
                }

                var resultDTO = _mapper.Map<IEnumerable<ServiceDTO>>(services);

                return Ok(resultDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Lỗi hệ thống.", details = ex.Message });
            }
        }

        // Lấy danh sách yêu cầu cập nhật dịch vụ đang chờ duyệt
        [HttpGet("pending-update-requests")]
        public async Task<IActionResult> GetPendingUpdateRequests()
        {
            try
            {
                var requests = await _serviceRepo.GetPendingUpdateRequestsAsync();

                return Ok(requests ?? new List<ServiceUpdateRequest>());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi khi lấy danh sách yêu cầu cập nhật dịch vụ.",
                    error = ex.Message
                });
            }
        }

        // Admin duyệt yêu cầu cập nhật dịch vụ
        [HttpPut("approve-update/{requestId}")]
        public async Task<IActionResult> ApproveUpdateRequest(int requestId)
        {
            try
            {
                int adminId = 1;

                await _serviceRepo.ApproveUpdateRequestAsync(requestId, adminId);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Yêu cầu cập nhật dịch vụ đã được duyệt thành công."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi khi duyệt yêu cầu cập nhật dịch vụ.",
                    error = ex.Message
                });
            }
        }

        // Admin từ chối yêu cầu cập nhật dịch vụ, không cần lý do
        [HttpPut("reject-update/{requestId}")]
        public async Task<IActionResult> RejectUpdateRequest(int requestId)
        {
            try
            {
                int adminId = 1;

                await _serviceRepo.RejectUpdateRequestAsync(requestId, adminId);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Yêu cầu cập nhật dịch vụ đã bị từ chối."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi khi từ chối yêu cầu cập nhật dịch vụ.",
                    error = ex.Message
                });
            }
        }
        // Lấy yêu cầu cập nhật đang chờ theo Business
        [HttpGet("business/{businessId}/pending-update-requests")]
        public async Task<IActionResult> GetPendingUpdateRequestsByBusiness(int businessId)
        {
            try
            {
                var requests = await _serviceRepo.GetPendingUpdateRequestsByBusinessAsync(businessId);
                return Ok(requests ?? new List<ServiceUpdateRequest>());
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "Lỗi khi lấy danh sách yêu cầu cập nhật theo business.",
                    error = ex.Message
                });
            }
        }

        // Business/Admin từ chối dịch vụ tạo mới theo businessId
        [HttpPut("business/{businessId}/reject/{serviceId}")]
        public async Task<IActionResult> RejectServiceByBusiness(int businessId, int serviceId)
        {
            try
            {
                await _serviceRepo.RejectServiceByBusinessAsync(serviceId, businessId);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Dịch vụ tạo mới đã bị từ chối."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // Business/Admin từ chối yêu cầu cập nhật theo businessId
        [HttpPut("business/{businessId}/reject-update/{requestId}")]
        public async Task<IActionResult> RejectUpdateRequestByBusiness(int businessId, int requestId)
        {
            try
            {
                await _serviceRepo.RejectUpdateRequestByBusinessAsync(requestId, businessId);
                await _unitOfWork.CompleteAsync();

                return Ok(new
                {
                    success = true,
                    message = "Yêu cầu cập nhật dịch vụ đã bị từ chối."
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
    }
}