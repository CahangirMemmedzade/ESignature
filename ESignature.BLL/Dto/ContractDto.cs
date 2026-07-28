using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.Dto;
using ESignature.DAL.Entities.Enum;

namespace ESignature.BLL.DTOs
{
    public record ContractDto : BaseDto
    {
        public int TemplateId { get; set; }

        public int CreatedByUserId { get; set; }

        public ContractStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
