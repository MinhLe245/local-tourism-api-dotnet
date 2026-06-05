using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceCategoriesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public ServiceCategoriesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/ServiceCategories
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _unitOfWork.ServiceCategories.GetAllAsync();
            return Ok(categories);
        }
        // lay theo id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _unitOfWork.ServiceCategories.GetByIdAsync(id);
            if (category == null) return NotFound();
            return Ok(category);
        }

        // POST: api/ServiceCategories
        [HttpPost]
        public async Task<IActionResult> Create(ServiceCategory category)
        {
            await _unitOfWork.ServiceCategories.AddAsync(category);
            var result = await _unitOfWork.CompleteAsync();

            if (result > 0) return Ok(category);
            return BadRequest("Không thể tạo loại dịch vụ.");
        }

        // PUT: api/ServiceCategories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ServiceCategory category)
        {
            if (id != category.Id) return BadRequest();

           await _unitOfWork.ServiceCategories.UpdateAsync(category);
            await _unitOfWork.CompleteAsync();

            return NoContent();
        }

        // DELETE: api/ServiceCategories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _unitOfWork.ServiceCategories.GetByIdAsync(id);
            if (category == null) return NotFound();

           await _unitOfWork.ServiceCategories.DeleteAsync(category);
            await _unitOfWork.CompleteAsync();

            return Ok(new { message = "Xóa thành công" });
        }
    }
}
