using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using ESignature.BLL.DTOs;
using ESignature.BLL.Service.Interface;
using ESignature.DAL.Entities;
using ESignature.DAL.Entities.Enum;
using ESignature.DAL.Repository.Interface;

namespace ESignature.BLL.Service
{
    public class ContractService : IContractService
    {
        private readonly IGenericRepository<Contract> _contractRepository;
        private readonly IGenericRepository<ContractParty> _contractPartyRepository;
        private readonly IMapper _mapper;

        public ContractService(
            IGenericRepository<Contract> contractRepository,
            IGenericRepository<ContractParty> contractPartyRepository,
            IMapper mapper)
        {
            _contractRepository = contractRepository;
            _contractPartyRepository = contractPartyRepository;
            _mapper = mapper;
        }

        public async Task<ContractDto?> GetByIdAsync(int id)
        {
            var contract = await _contractRepository.GetByIdAsync(id);
            return contract is null ? null : _mapper.Map<ContractDto>(contract);
        }

        public async Task<IEnumerable<ContractDto>> GetAllAsync()
        {
            var contracts = await _contractRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ContractDto>>(contracts);
        }

        public async Task<IEnumerable<ContractDto>> GetMyContractsAsync(int userId)
        {
            var myContractIds = (await _contractPartyRepository
                .GetAllByConditionAsync(x => x.UserId == userId))
                .Select(x => x.ContractId)
                .Distinct()
                .ToList();

            var contracts = await _contractRepository
                .GetAllByConditionAsync(x => myContractIds.Contains(x.Id));

            return _mapper.Map<IEnumerable<ContractDto>>(contracts);
        }

        public async Task<int> AddAsync(ContractDto dto)
        {
            var contract = _mapper.Map<Contract>(dto);
            contract.CreatedAt = DateTime.UtcNow;

            await _contractRepository.AddAsync(contract);
            return contract.Id;
        }

        public async Task<bool> UpdateAsync(ContractDto dto)
        {
            var contract = await _contractRepository.GetByIdAsync(dto.Id);
            if (contract is null) return false;

            contract.TemplateId = dto.TemplateId;
            contract.Status = dto.Status;

            await _contractRepository.UpdateAsync(contract);
            return true;
        }

        public async Task<bool> UpdateStatusAsync(int contractId, ContractStatus newStatus)
        {
            var contract = await _contractRepository.GetByIdAsync(contractId);
            if (contract is null) return false;

            contract.Status = newStatus;
            await _contractRepository.UpdateAsync(contract);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var contract = await _contractRepository.GetByIdAsync(id);
            if (contract is null) return false;

            await _contractRepository.DeleteAsync(id);
            return true;
        }
    }
}
