using LocalTourism.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace LocalTourism.Domain.Entities
{
    public class ServiceOption :BaseEntity
    {
        public int ServiceId { get; set; }
        [MaxLength(255)]
        public string Name { get; set; } = null!;

        public int? MaxAudult { get; set; } = 2;
        public int TotalInventory { get; set; } = 1; 
        public int AvailableInventory { get; set; } = 1;

        [Column(TypeName ="decimal(18,2)")]
        public decimal Price { get; set; }
        [MaxLength(500)]
        public string? Description { get; set; }

      
        public int DiscountPercent { get; set; } = 0;
        public DateTime? Discountstart { get; set; }
        public DateTime? Discountend { get; set;}

       
        public virtual Service Service { get; set; } =null!;

        public virtual ICollection<BookingDetail> BookingDetails { get; set; } = new List<BookingDetail>();
        public virtual ICollection<AdminWallet> AdminTransactions { get; set; } = new List<AdminWallet>();

    }
}
