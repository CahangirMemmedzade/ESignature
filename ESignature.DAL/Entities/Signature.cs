using System;
using System.Collections.Generic;
using System.Text;

namespace ESignature.DAL.Entities
{
    public class Signature : BaseEntity
    {
        public int ContractId { get; set; }
        public Contract Contract { get; set; }

        public int UserId { get; set; }
        public AppUser User { get; set; }

        public string SignatureType { get; set; }

        public DateTime Timestamp { get; set; }

        public string IpAddress { get; set; }
    }
}
