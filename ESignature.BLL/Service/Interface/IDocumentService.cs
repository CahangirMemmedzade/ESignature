using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.DTOs;

namespace ESignature.BLL.Service.Interface
{
    public interface IDocumentService
    {
        Task<DocumentDto?> GetByIdAsync(int id);
        Task<IEnumerable<DocumentDto>> GetAllAsync();
        Task<DocumentDto?> GetByContractIdAsync(int contractId);
        Task<int> AddAsync(DocumentDto dto);
        Task<bool> UpdateAsync(DocumentDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
