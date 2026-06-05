    using LocalTourism.Domain.Common;
    using System;
    using System.Collections.Generic;
    using System.Text;

    namespace LocalTourism.Domain.Entities
    {
        public class AdminTransaction :BaseEntity
        {
            public decimal Amount { get; set; }
            public byte Type { get; set; } // 1: Thu phí sàn, 2: Chi trả DN, 3: Hoàn tiền khách
            public int? PaymentId { get; set; }
            public virtual Payment? Payment { get; set; }
            public int? BusinessId { get; set; }
            public virtual BusinessProfile Business { get; set; } = null!;
            public int? ServiceOptionId { get; set; }
            public virtual ServiceOption ServiceOption { get; set; } = null!;
            public int AdminWalletId { get; set; }
            public virtual AdminWallet AdminWallet { get; set; } = null!;
            public string Description { get; set; } = null!;
            public decimal BalanceAfter { get; set; }
            public DateTime TransactionDate { get; set; } = DateTime.Now;
        }
    }
