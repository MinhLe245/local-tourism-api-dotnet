using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Interfaces
{
    public interface IPlaceRepository
    {
        Task<IEnumerable<Place>> GetAllPlaceAsync(bool includeDeleted = false);
        Task<Place?> GetPlaceByIdAsync(int id);
        Task<IEnumerable<Place>> GetPlacesByUserIdAsync(int userId);
        Task AddPlaceAsync(Place place);
        void UpdatePlace(Place place);
        Task DeletePlaceAsync(int id);
        Task<IEnumerable<Place>> GetTop5MostLikedPlacesAsync();
        Task<Place?> GetPlaceByIdForUpdateAsync(int id);
        Task<bool> HasUserLikedPlaceAsync(int placeId, int userId);
        Task LikePlaceAsync(int placeId, int userId);
        Task UnlikePlaceAsync(int placeId, int userId);
        Task<IEnumerable<Place>> SearchPlacesAsync(string? key, string? province);
    }
}
