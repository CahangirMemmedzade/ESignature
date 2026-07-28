using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.DTOs;

namespace ESignature.BLL.Service.Interface
{
    public interface ISignatureService
    {
        Task<SignatureDto?> GetByIdAsync(int id);
        Task<IEnumerable<SignatureDto>> GetAllAsync();
        Task<IEnumerable<SignatureDto>> GetAllByContractIdAsync(int contractId);
        Task<int> AddAsync(SignatureDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
