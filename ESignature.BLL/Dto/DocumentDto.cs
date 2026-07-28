using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ESignature.BLL.Dto;

namespace ESignature.BLL.DTOs
{
    public record DocumentDto : BaseDto
    {
        public int ContractId { get; set; }

        [Required]
        public string FileUrl { get; set; }

        [Required]
        public string Hash { get; set; }
    }
}
