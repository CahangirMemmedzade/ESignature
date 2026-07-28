using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.DTOs;

namespace ESignature.BLL.Service.Interface
{
    public interface IContractPartyService
    {
        Task<IEnumerable<ContractPartyDto>> GetByPersonIdAsync(int personId);

        Task<ContractPartyDto> GetByIdAsync(int contractPartyId);
    }
}
