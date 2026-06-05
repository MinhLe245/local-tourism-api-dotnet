using System;
using System.Collections.Generic;
using System.Text;

namespace LocalTourism.Domain.DTOs
{
    public class CommentCreateDTO
    {
        public string Content { get; set; } = string.Empty;
        public int PostId { get; set; }
        public int? ParentId { get; set; } 

    }
}
