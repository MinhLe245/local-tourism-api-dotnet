using AutoMapper;
using LocalTourism.Application.DTOs;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceOptionsController : ControllerBase
    {
        private readonly IServiceOptionRepository _repository;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork; 

        public ServiceOptionsController(IServiceOptionRepository repository, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        [HttpGet("service/{serviceId}")]
        public async Task<ActionResult<IEnumerable<ServiceOptionDTO>>> GetByServiceId(int serviceId)
        {
            var options = await _repository.GetByServiceIdAsync(serviceId);

            var result = _mapper.Map<IEnumerable<ServiceOptionDTO>>(options ?? new List<ServiceOption>());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceOptionDTO>> GetById(int id)
        {
            var option = await _repository.GetByIdAsync(id);
            if (option == null) return NotFound("Không tìm thấy tùy chọn dịch vụ này.");

            return Ok(_mapper.Map<ServiceOptionDTO>(option));
        }

        // 3. Thêm mới Option
        [HttpPost]
        public async Task<ActionResult<ServiceOptionDTO>> Create([FromBody] CreateServiceOptionDTO dto)
        {

            if (dto == null) return BadRequest("Dữ liệu gửi lên bị trống (null)");

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var serviceOptions = await _repository.GetByIdWithCategoryAsync(dto.ServiceId);
            if(serviceOptions == null) return NotFound("Dịch vụ không tồn tại!");
            if(serviceOptions.ServiceCategory == null || !serviceOptions.ServiceCategory.IsBookingEnabled) return BadRequest("Dịch vụ này là dịch vụ thông tin, chỉ để giới thiệu không được phép tạo,hủy options!");

            var entity = _mapper.Map<ServiceOption>(dto);

            entity.AvailableInventory = dto.TotalInventory;
            entity.CreatedAt = DateTime.Now;
            entity.IsDeleted = false;

            await _repository.AddAsync(entity);
            await _unitOfWork.CompleteAsync();

            var resultDto = _mapper.Map<ServiceOptionDTO>(entity);
            return CreatedAtAction(nameof(GetById), new { id = entity.Id }, resultDto);
        }
        // 4. Cập nhật Option
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateServiceOptionDTO dto)
        {
            var existingOption = await _repository.GetByIdAsync(id);
            if (existingOption == null) return NotFound();

       
            _mapper.Map(dto, existingOption);
            existingOption.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(existingOption);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // 5. Xóa mềm (Soft Delete)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var option = await _repository.GetByIdAsync(id);
            if (option == null) return NotFound();

            await _repository.SoftDeleteAsync(id);
            await _unitOfWork.CompleteAsync();

            return Ok(new { message = "Xóa tùy chọn dịch vụ thành công." });
        }
    }
}