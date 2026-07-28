using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ESignature.BLL.Dto
{
    public record HuquqiPersonDto : BaseDto
    {
        [Required]
        [StringLength(100, MinimumLength = 2)]
        public string CompanyName { get; set; }

        [Required]
        [StringLength(500)]
        public string PersonInformation { get; set; }

        [Required]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "VÖEN kodu 10 simvoldan ibarət olmalıdır.")]
        public string VoenCode { get; set; }
    }
}
