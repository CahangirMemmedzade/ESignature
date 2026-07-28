using System;
using System.Collections.Generic;
using System.Text;

namespace ESignature.DAL.Entities
{
    public class ContractParty : BaseEntity
    {
        public int ContractId { get; set; }
        public Contract Contract { get; set; }

        public int? UserId { get; set; }
        public AppUser User { get; set; }

        public string FinOrVoen { get; set; }

        public string Role { get; set; }

        public bool Signed { get; set; }

        public DateTime? SignedAt { get; set; }
    }
}
