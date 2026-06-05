using LocalTourism.Domain.Common;
using LocalTourism.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LocalTourism.Domain.Entities
{
    public class AdminWallet : BaseEntity
    {

        public decimal TotalBalance { get; set; }
        public decimal CommissionBalance { get; set; }
        public decimal PendingPayout { get; set; }

        [MaxLength(50)]
        public string BankName { get; set; } = null!;

        [MaxLength(50)]
        public string AccountNumber { get; set; } = null!;

        [MaxLength(100)]
        public string AccountHolder { get; set; } = null!;

        public virtual ICollection<AdminTransaction> Transactions { get; set; } = new List<AdminTransaction>();
    }
}