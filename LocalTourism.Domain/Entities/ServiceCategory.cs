using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.Entities
{
    public class ServiceCategory
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public bool IsBookingEnabled { get; set; } 
        public virtual ICollection<Service> Services { get; set; } = new List<Service>();

    }
}
