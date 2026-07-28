using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.Dto;

namespace ESignature.BLL.DTOs
{
    public record SignatureDto : BaseDto
    {
        public int ContractId { get; set; }

        public int UserId { get; set; }

        public string SignatureType { get; set; }

        public DateTime Timestamp { get; set; }

        public string IpAddress { get; set; }
    }
}
