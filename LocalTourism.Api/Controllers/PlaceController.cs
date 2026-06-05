using LocalTourism.Domain.DTOs.Place;
using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LocalTourism.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlacesController : ControllerBase
    {
        private readonly IPlaceRepository _placeRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PlacesController(
            IPlaceRepository placeRepository,
            IUnitOfWork unitOfWork)
        {
            _placeRepository = placeRepository;
            _unitOfWork = unitOfWork;
        }

        // GET: api/places
        [HttpGet]
        public async Task<IActionResult> GetAllPlaces()
        {
            var places = await _placeRepository.GetAllPlaceAsync();

            var result = places.Select(p => new PlaceDTO
            {
                Id = p.Id,
                UserId = p.UserId,
                Name = p.Name,
                Description = p.Description,
                Address = p.Address,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                ImageUrl = p.ImageUrl,
                TotalLikes = p.TotalLikes,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            });

            return Ok(result);
        }

        // GET: api/places/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPlaceById(int id)
        {
            var place = await _placeRepository.GetPlaceByIdAsync(id);

            if (place == null)
                return NotFound("Không tìm thấy địa điểm!");

            var result = new PlaceDTO
            {
                Id = place.Id,
                UserId = place.UserId,
                Name = place.Name,
                Description = place.Description,
                Address = place.Address,
                Latitude = place.Latitude,
                Longitude = place.Longitude,
                ImageUrl = place.ImageUrl,
                TotalLikes = place.TotalLikes,
                Status = place.Status,
                CreatedAt = place.CreatedAt
            };

            return Ok(result);
        }

        // GET: api/places/user/3
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetPlacesByUserId(int userId)
        {
            var places = await _placeRepository.GetPlacesByUserIdAsync(userId);

            var result = places.Select(p => new PlaceDTO
            {
                Id = p.Id,
                UserId = p.UserId,
                Name = p.Name,
                Description = p.Description,
                Address = p.Address,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                ImageUrl = p.ImageUrl,
                TotalLikes = p.TotalLikes,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            });

            return Ok(result);
        }

        // GET: api/places/top-liked
        [HttpGet("top-liked")]
        public async Task<IActionResult> GetTop5MostLikedPlaces()
        {
            var places = await _placeRepository.GetTop5MostLikedPlacesAsync();

            var result = places.Select(p => new PlaceDTO
            {
                Id = p.Id,
                UserId = p.UserId,
                Name = p.Name,
                Description = p.Description,
                Address = p.Address,
                Latitude = p.Latitude,
                Longitude = p.Longitude,
                ImageUrl = p.ImageUrl,
                TotalLikes = p.TotalLikes,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            });

            return Ok(result);
        }

        // POST: api/places/user/3
        [HttpPost("user/{userId}")]
        public async Task<IActionResult> CreatePlace(int userId, [FromBody] CreatePlaceDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var place = new Place
            {
                UserId = userId,
                Name = dto.Name,
                Description = dto.Description,
                Address = dto.Address,
                Latitude = dto.Latitude,
                Longitude = dto.Longitude,
                ImageUrl = dto.ImageUrl,
                TotalLikes = 0,
                Status = true,
                CreatedAt = DateTime.Now
            };

            await _placeRepository.AddPlaceAsync(place);
            await _unitOfWork.CompleteAsync();

            return Ok(new
            {
                message = "Tạo địa điểm thành công!",
                placeId = place.Id
            });
        }

        // PUT: api/places/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePlace(int id, [FromBody] CreatePlaceDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var place = await _placeRepository.GetPlaceByIdForUpdateAsync(id);

            if (place == null)
                return NotFound("Không tìm thấy địa điểm!");

            place.Name = dto.Name;
            place.Description = dto.Description;
            place.Address = dto.Address;
            place.Latitude = dto.Latitude;
            place.Longitude = dto.Longitude;
            place.ImageUrl = dto.ImageUrl;
            place.UpdatedAt = DateTime.Now;

            _placeRepository.UpdatePlace(place);
            await _unitOfWork.CompleteAsync();

            return Ok("Cập nhật địa điểm thành công!");
        }

        // DELETE: api/places/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlace(int id)
        {
            await _placeRepository.DeletePlaceAsync(id);
            await _unitOfWork.CompleteAsync();

            return Ok("Xóa địa điểm thành công!");
        }
        // check liked
        [HttpGet("{placeId}/like/{userId}")]
        public async Task<IActionResult> HasUserLiked(int placeId, int userId)
        {
            var result = await _placeRepository.HasUserLikedPlaceAsync(placeId, userId);
            return Ok(result);
        }

        // like 
        [HttpPost("{placeId}/like/{userId}")]
        public async Task<IActionResult> LikePlace(int placeId, int userId)
        {
            await _placeRepository.LikePlaceAsync(placeId, userId);
            await _unitOfWork.CompleteAsync();
            return Ok(new { message = "Đã thích địa điểm" });
        }

        // unlike 
        [HttpDelete("{placeId}/like/{userId}")]
        public async Task<IActionResult> UnlikePlace(int placeId, int userId)
        {
            await _placeRepository.UnlikePlaceAsync(placeId, userId);
            await _unitOfWork.CompleteAsync();
            return Ok(new { message = "Đã bỏ thích địa điểm" });
        }
        // tim kiem 
        [HttpGet("search")]
        public async Task<IActionResult> SearchPlaces(
             [FromQuery] string? key,
             [FromQuery] string? province)
        {
            var places = await _placeRepository.SearchPlacesAsync(key, province);
            return Ok(places);
        }
    }
}
