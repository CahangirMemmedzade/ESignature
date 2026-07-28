using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ESignature.BLL.Dto;
using ESignature.DAL.Entities.Enum;

namespace ESignature.BLL.DTOs
{
    public record TemplateDto : BaseDto
    {
        public TemplateCategory Category { get; set; }

        public string Description { get; set; }

        public string SchemaJson { get; set; }
    }
}
