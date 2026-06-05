    using LocalTourism.Domain.Common;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Text;

    namespace LocalTourism.Domain.Entities
    {
        public class BussinessWallet:BaseEntity
        {
            public int BusinessId { get; set; }
        
            //phi san

            [Column(TypeName="decimal(5,2)")]
            public decimal Commission { get; set; } = 10.0m;
            // tien phi san chua tra
             [Column(TypeName = "decimal(18,2)")]
            public decimal UnpaidFees { get; set; } = 0;
            //tong doanh thu tu truoc den nay 
            [Column(TypeName = "decimal(18,2)")]
            public decimal TotalRevenue { get; set; } = 0;
            public DateTime LastUpdate { get; set; } = DateTime.Now;

            // noi vs business
            public virtual BusinessProfile BusinessProfile { get; set; } = null!;



        }
    }
