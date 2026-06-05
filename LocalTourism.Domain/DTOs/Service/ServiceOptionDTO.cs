using System;

namespace LocalTourism.Application.DTOs
{
    public class ServiceOptionDTO
    {
        public int Id { get; set; }
        public int ServiceId { get; set; }
        public string Name { get; set; } = null!;
        public int? MaxAudult { get; set; }
        public int TotalInventory { get; set; }
        public int AvailableInventory { get; set; }
        public decimal Price { get; set; }
        public string? Description { get; set; }
        public int DiscountPercent { get; set; }
        public DateTime? Discountstart { get; set; }
        public DateTime? Discountend { get; set; }
        public string? ServiceName { get; set; }    
    }
}