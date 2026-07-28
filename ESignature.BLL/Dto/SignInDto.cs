using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.Dto.Enum;

namespace ESignature.BLL.Dto
{
    public record SignInDto
    {
        public PersonType PersonType { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string FatherName { get; set; }
        public string PersonInfo { get; set; }
        public string CompanyName { get; set; }
        public string FinOrVoen { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
    }
}
