namespace LocalTourism.Domain.DTOs.Service
{
    public class BusinessServiceManagementDTO
    {
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public string? Avatar { get; set; }
        public int TotalServices { get; set; }
        public int TotalOptions { get; set; }
        public decimal TotalRevenue { get; set; } 
        public decimal CommissionRate { get; set; }
        public double AverageRating { get; set; }
    }

    public class BusinessServiceDetailDTO
    {
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty;
        public List<ServiceItemDTO> Services { get; set; } = new();
    }

    public class ServiceItemDTO
    {
        public int ServiceId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public bool Status { get; set; }
        public List<OptionItemDTO> Options { get; set; } = new();
    }

    public class OptionItemDTO
    {
        public int OptionId { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsActive { get; set; } 
    }
}