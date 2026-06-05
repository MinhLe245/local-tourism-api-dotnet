using LocalTourism.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace LocalTourism.Domain.Entities
{
    public class CustomerProfile : BaseEntity
    {
        public int UserId { get; set; }
        [MaxLength(100)]
        public string FullName { get; set; } = null!;

        [MaxLength(20)]
        public string Gender { get; set; } = null!;
        public string? Avatar { get; set; } 

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth {  get; set; }

        [MaxLength(50)]
        public string? Address { get; set; }

        [Required]
        public virtual User User { get; set; } = null!;


    }
}
