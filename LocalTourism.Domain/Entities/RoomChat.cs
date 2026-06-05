using LocalTourism.Domain.Common;
using System;
using System.Collections.Generic;

namespace LocalTourism.Domain.Entities
{
    public class RoomChat : BaseEntity
    {
        public int User1Id { get; set; }
        public int User2Id { get; set; }

        public virtual User? User1 { get; set; } = null!;
        public virtual User? User2 { get; set; } = null!;

        public virtual ICollection<ChatMessage> ChatMessages { get; set; } = new List<ChatMessage>();
    }
}