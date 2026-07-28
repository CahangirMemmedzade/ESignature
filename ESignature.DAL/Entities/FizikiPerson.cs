using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace ESignature.DAL.Entities
{
    public class FizikiPerson : Person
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
        [StringLength(7, MinimumLength = 7, ErrorMessage = "FIN kodu 7 simvoldan ibarət olmalıdır.")]
        public string FinCode { get; set; }
    }
}


