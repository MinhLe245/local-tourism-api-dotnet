    using LocalTourism.Domain.Common;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

    namespace LocalTourism.Domain.Entities
    {
        public class Service :BaseEntity
        {
            public int BusinessId { get; set; }

            [MaxLength(255)]
            public string Name { get; set; } = string.Empty;

            [MaxLength(500)]
            public string Address { get; set; } = null!;
            [MaxLength(50)]
             public int ServiceCategoryId { get; set; }

            [MaxLength(500)]        
            public string? VideoUrl {  get; set; }
            public string? Image { get; set; }

            [MaxLength(500)]
            public string? Description { get; set; }
            public byte PaymentMethod { get; set; } = 1; // 0: Trực tiếp, 1: Online
        public virtual BusinessProfile BusinessProfile { get; set; } = null!;

            public virtual ICollection<ServiceOption> ServiceOptions { get; set; } = new List<ServiceOption>();
            public virtual ICollection<ServiceReview> ServiceReviews { get; set; } = new List<ServiceReview>();
            public virtual ServiceCategory ServiceCategory { get; set; } = default!;









    }
}
