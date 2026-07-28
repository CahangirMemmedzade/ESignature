using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace ESignature.DAL.Entities
{
    public class AppUser : IdentityUser<int>
    {
        public int PersonId { get; set; }
        public Person Person { get; set; }
    }
}
