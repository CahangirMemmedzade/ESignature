using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using ESignature.DAL.Entities.Enum;

namespace ESignature.DAL.Entities
{
    public class Template : BaseEntity
    {
        [Required]
        public TemplateCategory Category { get; set; }

        public string Description { get; set; }

        public string SchemaJson { get; set; }
    }
}
