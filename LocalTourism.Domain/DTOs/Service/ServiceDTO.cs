namespace LocalTourism.Application.DTOs
{
    public class ServiceDTO
    {
        public int Id { get; set; }
        public int BusinessId { get; set; }
        public string BusinessName { get; set; } = string.Empty; 
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsBookingEnabled { get; set; }

        public string? VideoUrl { get; set; }
        public string? Image { get; set; }
        public string? Description { get; set; }
        public int CancellationDeadlineDays { get; set; }
        public bool Status { get; set; }
        public byte PaymentMethod { get; set; }
        public double AverageRating { get; set; }
    }
}