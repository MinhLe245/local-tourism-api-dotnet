using LocalTourism.Domain.Common;

namespace LocalTourism.Domain.Entities
{
    public class PlaceLike : BaseEntity
    {
        public int PlaceId { get; set; }
        public virtual Place Place { get; set; } = null!;

        public int UserId { get; set; }
        public virtual User User { get; set; } = null!;
    }
}