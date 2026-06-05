using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Entities
{
    public class ServiceUpdateRequest
    {
        public int Id { get; set; }

        public int ServiceId { get; set; }
        public Service Service { get; set; }= null!;

        public int BusinessId { get; set; }

        public string Name { get; set; }= string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string? VideoUrl { get; set; }
        public byte PaymentMethod { get; set; }

        public int Status { get; set; }
        // 0 = Chờ duyệt
        // 1 = Đã duyệt
        // 2 = Từ chối
        public DateTime CreatedAt { get; set; }
        public DateTime? ReviewedAt { get; set; }
        public int? ReviewedBy { get; set; }
    }
}
