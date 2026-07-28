using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;



namespace ESignature.DAL.Entities
{
    public class HuquqiPerson : Person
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


