using System;
using System.Collections.Generic;
using System.Text;

namespace ESignature.DAL.Entities
{
    public abstract class Person : BaseEntity
    {
        public string Email { get; set; }
        public int PhoneNumber { get; set; }
    }
}
