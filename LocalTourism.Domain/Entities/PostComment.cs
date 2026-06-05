using LocalTourism.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.Entities
{
    public  class PostComment :BaseEntity
    {
        public int PostId { get; set; } 
        public int UserId { get; set; }
        public int? ParentId { get; set; }
        public virtual PostComment? Parent { get; set; }
        public virtual ICollection<PostComment> Replies { get; set; } = new List<PostComment>();

        public string Content { get; set; } = string.Empty;
        public virtual Post Posts { get; set; } = null!;
        public virtual User Users { get; set; } = null!;
    }
}
