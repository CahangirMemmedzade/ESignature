using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ESignature.DAL.Entities.Enum;

namespace ESignature.DAL.Entities
{
    public class Contract : BaseEntity
    {
        public int TemplateId { get; set; }
        public Template Template { get; set; }

        public int CreatedByUserId { get; set; }
        public AppUser CreatedByUser { get; set; }
        public Document Document { get; set; }

        [Required]
        public ContractStatus Status { get; set; } = ContractStatus.Draft;

        public DateTime CreatedAt { get; set; }

        public ICollection<ContractParty> ContractParties { get; set; }
        public ICollection<Signature> Signatures { get; set; }
    }
}
