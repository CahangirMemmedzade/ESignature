using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.DTOs;
using ESignature.DAL.Entities.Enum;

namespace ESignature.BLL.Service.Interface
{
    public interface IContractService
    {
        Task<ContractDto?> GetByIdAsync(int id);
        Task<IEnumerable<ContractDto>> GetAllAsync();
        Task<IEnumerable<ContractDto>> GetMyContractsAsync(int userId);
        Task<int> AddAsync(ContractDto dto);
        Task<bool> UpdateAsync(ContractDto dto);
        Task<bool> UpdateStatusAsync(int contractId, ContractStatus newStatus);
        Task<bool> DeleteAsync(int id);
    }
}
