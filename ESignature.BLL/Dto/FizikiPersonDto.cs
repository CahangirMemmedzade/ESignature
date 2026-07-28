using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ESignature.BLL.Dto
{
    public record FizikiPersonDto : BaseDto
    {
        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Name { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string Surname { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2)]
        public string FatherName { get; set; }

        [Required]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "FIN kodu 6 simvoldan ibarət olmalıdır.")]
        public string FinCode { get; set; }
    }
}
