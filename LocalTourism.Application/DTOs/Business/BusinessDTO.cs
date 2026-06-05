using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace LocalTourism.Application.DTOs.Business
{
    public class BusinessDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        [JsonPropertyName("businessName")]
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!; 
        public string Phone { get; set; } = null!; 
        public string Address { get; set; } = null!;
        public string TaxCode { get; set; } = null!;
        public string? Description { get; set; }
        public string TaxCodeImage { get; set; } = null!;
        public string OwnerID { get; set; } = null!;
        public byte Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? BusinessAvatar { get; set; }
    }
}
