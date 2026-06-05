using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
namespace LocalTourism.Domain.Common
{
    public class BaseEntity
    {
        // khoa chinh
        public int Id { get; set; }
        //thoi gian tao
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public string? CreatedBy { get; set; }

        // 0: Pending (Chờ duyệt), 1: Approved (Đã duyệt), 2: Rejected (Từ chối)
        [Column("Status")]
        public byte Status { get; set; } = 0;
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public bool IsActive { get; set; } = true;
        //xoa mem de khi xoa du lieu van con trong DB 
        public bool IsDeleted { get; set; } = false;

    }
}
