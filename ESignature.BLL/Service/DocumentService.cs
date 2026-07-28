using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ESignature.BLL.DTOs;
using ESignature.BLL.Service.Interface;
using ESignature.DAL.Entities;
using ESignature.DAL.Repository.Interface;

namespace ESignature.BLL.Service
{
    public class DocumentService : IDocumentService
    {
        private readonly IGenericRepository<Document> _documentRepository;
        private readonly IMapper _mapper;

        public DocumentService(
            IGenericRepository<Document> documentRepository,
            IMapper mapper)
        {
            _documentRepository = documentRepository;
            _mapper = mapper;
        }

        public async Task<DocumentDto?> GetByIdAsync(int id)
        {
            var document = await _documentRepository.GetByIdAsync(id);
            return document is null ? null : _mapper.Map<DocumentDto>(document);
        }

        public async Task<IEnumerable<DocumentDto>> GetAllAsync()
        {
            var documents = await _documentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<DocumentDto>>(documents);
        }

        public async Task<DocumentDto?> GetByContractIdAsync(int contractId)
        {
            var document = await _documentRepository
                .GetByConditionAsync(x => x.ContractId == contractId);

            return document is null ? null : _mapper.Map<DocumentDto>(document);
        }

        public async Task<int> AddAsync(DocumentDto dto)
        {
            var document = _mapper.Map<Document>(dto);
            await _documentRepository.AddAsync(document);
            return document.Id;
        }

        public async Task<bool> UpdateAsync(DocumentDto dto)
        {
            var document = await _documentRepository.GetByIdAsync(dto.Id);
            if (document is null) return false;

            document.FileUrl = dto.FileUrl;
            document.Hash = dto.Hash;

            await _documentRepository.UpdateAsync(document);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var document = await _documentRepository.GetByIdAsync(id);
            if (document is null) return false;

            await _documentRepository.DeleteAsync(id);
            return true;
        }
    }
}
