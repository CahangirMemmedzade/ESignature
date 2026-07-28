using System;
using System.Collections.Generic;
using System.Text;

namespace ESignature.DAL.Entities.Enum
{
    public enum ContractStatus
    {
        Draft,
        Pending,
        PartiallySigned,
        FullySigned,
        Rejected
    }
}
