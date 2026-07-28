using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ESignature.DAL.Entities
{
    public class Document : BaseEntity
    {
        public int ContractId { get; set; }
        public Contract Contract { get; set; }

        [Required]
        public string FileUrl { get; set; }

        [Required]
        public string Hash { get; set; }
    }
}