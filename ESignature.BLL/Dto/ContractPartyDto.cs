using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.Dto;

namespace ESignature.BLL.DTOs
{
    public record ContractPartyDto : BaseDto
    {
        public int ContractId { get; set; }

        public int? UserId { get; set; }

        public string FinOrVoen { get; set; }

        public string Role { get; set; }

        public bool Signed { get; set; }

        public DateTime? SignedAt { get; set; }
    }
}