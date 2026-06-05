using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.DTOs.Post
{
    public class PostSummaryDTO
    {
        public int TotalPosts { get; set; }      
        public int SystemPosts { get; set; }      
        public int UserPosts { get; set; }        
        public int DeletedPosts { get; set; }          
        public int PostsToday { get; set; }        
    }
}
