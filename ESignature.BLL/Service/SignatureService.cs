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
    public class SignatureService : ISignatureService
    {
        private readonly IGenericRepository<Signature> _signatureRepository;
        private readonly IMapper _mapper;

        public SignatureService(
            IGenericRepository<Signature> signatureRepository,
            IMapper mapper)
        {
            _signatureRepository = signatureRepository;
            _mapper = mapper;
        }

        public async Task<SignatureDto?> GetByIdAsync(int id)
        {
            var signature = await _signatureRepository.GetByIdAsync(id);
            return signature is null ? null : _mapper.Map<SignatureDto>(signature);
        }

        public async Task<IEnumerable<SignatureDto>> GetAllAsync()
        {
            var signatures = await _signatureRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<SignatureDto>>(signatures);
        }

        public async Task<IEnumerable<SignatureDto>> GetAllByContractIdAsync(int contractId)
        {
            var signatures = await _signatureRepository
                .GetAllByConditionAsync(x => x.ContractId == contractId);

            return _mapper.Map<IEnumerable<SignatureDto>>(signatures);
        }

        public async Task<int> AddAsync(SignatureDto dto)
        {
            var signature = _mapper.Map<Signature>(dto);
            signature.Timestamp = DateTime.UtcNow;

            await _signatureRepository.AddAsync(signature);
            return signature.Id;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var signature = await _signatureRepository.GetByIdAsync(id);
            if (signature is null) return false;

            await _signatureRepository.DeleteAsync(id);
            return true;
        }
    }
}
