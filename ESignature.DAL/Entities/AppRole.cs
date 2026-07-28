using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;

namespace ESignature.DAL.Entities
{
    public class AppRole : IdentityRole<int>
    {
        public string Description { get; set; }
        

    }
}
