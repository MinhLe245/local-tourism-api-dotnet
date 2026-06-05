using LocalTourism.Domain.Entities;
using LocalTourism.Domain.Interfaces;
using LocalTourism.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LocalTourism.Infrastructure.Repositories
{
    public class PlaceRepository : IPlaceRepository
    {
        private readonly AppDbContext _context;

        public PlaceRepository(AppDbContext context)
        {
            _context = context;
        }

        // Lấy tất cả địa điểm
        public async Task<IEnumerable<Place>> GetAllPlaceAsync(bool includeDeleted = false)
        {
            return await _context.Places
                .Where(p => includeDeleted || !p.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
        }

        // Lấy địa điểm theo Id
        public async Task<Place?> GetPlaceByIdAsync(int id)
        {
            return await _context.Places
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }

        // Lấy địa điểm theo UserId
        public async Task<IEnumerable<Place>> GetPlacesByUserIdAsync(int userId)
        {
            return await _context.Places
                .Where(p => p.UserId == userId && !p.IsDeleted)
                .AsNoTracking()
                .ToListAsync();
        }

        // Thêm địa điểm
        public async Task AddPlaceAsync(Place place)
        {
            await _context.Places.AddAsync(place);
        }

        // Sửa địa điểm
        public void UpdatePlace(Place place)
        {
            _context.Places.Update(place);
        }

        // Xóa mềm địa điểm
        public async Task DeletePlaceAsync(int id)
        {
            var place = await _context.Places.FindAsync(id);

            if (place == null)
                throw new Exception("Không tìm thấy địa điểm!");

            place.IsDeleted = true;


            _context.Places.Update(place);
        }
        // Lấy top 5 địa điểm nhiều lượt like nhất
        public async Task<IEnumerable<Place>> GetTop5MostLikedPlacesAsync()
        {
            return await _context.Places
                .Where(p => !p.IsDeleted)
                .Include(p => p.PlaceLikes)
                .OrderByDescending(p => p.PlaceLikes.Count)
                .Take(5)
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Place?> GetPlaceByIdForUpdateAsync(int id)
        {
            return await _context.Places
                .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
        }

        // like 
        public async Task<bool> HasUserLikedPlaceAsync(int placeId, int userId)
        {
            return await _context.PlaceLikes
                .AnyAsync(x => x.PlaceId == placeId && x.UserId == userId);
        }

        public async Task LikePlaceAsync(int placeId, int userId)
        {
            var place = await _context.Places.FirstOrDefaultAsync(x => x.Id == placeId);

            if (place == null)
                throw new Exception("Không tìm thấy địa điểm");

            var alreadyLiked = await HasUserLikedPlaceAsync(placeId, userId);

            if (alreadyLiked)
                throw new Exception("Bạn đã thích địa điểm này rồi");

            await _context.PlaceLikes.AddAsync(new PlaceLike
            {
                PlaceId = placeId,
                UserId = userId,
                CreatedAt = DateTime.Now
            });

            place.TotalLikes += 1;
        }

        public async Task UnlikePlaceAsync(int placeId, int userId)
        {
            var place = await _context.Places.FirstOrDefaultAsync(x => x.Id == placeId);

            if (place == null)
                throw new Exception("Không tìm thấy địa điểm");

            var like = await _context.PlaceLikes
                .FirstOrDefaultAsync(x => x.PlaceId == placeId && x.UserId == userId);

            if (like == null)
                throw new Exception("Bạn chưa thích địa điểm này");

            _context.PlaceLikes.Remove(like);

            if (place.TotalLikes > 0)
                place.TotalLikes -= 1;
        }
        public async Task<IEnumerable<Place>> SearchPlacesAsync(string? key, string? province)
        {
            var query = _context.Places
                .Where(p => !p.IsDeleted)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(key))
            {
                key = key.Trim().ToLower();

                query = query.Where(p =>
                    p.Name.ToLower().Contains(key)
                );
            }

            if (!string.IsNullOrWhiteSpace(province))
            {
                province = province.Trim().ToLower();

                query = query.Where(p =>
                    p.Address.ToLower().Contains(province)
                );
            }

            return await query
                .AsNoTracking()
                .ToListAsync();
        }
    }
}