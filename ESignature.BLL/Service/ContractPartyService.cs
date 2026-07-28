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
    public class ContractPartyService : IContractPartyService
    {
        private readonly IGenericRepository<ContractParty> _contractPartyRepository;
        private readonly IMapper _mapper;

        public ContractPartyService(IGenericRepository<ContractParty> contractPartyRepository, IGenericRepository<Person> personRepository, IMapper mapper)
        {
            _contractPartyRepository = contractPartyRepository;
            _mapper = mapper;
        }

        public async Task<ContractPartyDto> GetByIdAsync(int contractPartyId)
        {
            var contractParty = await _contractPartyRepository.GetByIdAsync(contractPartyId);
            if (contractParty == null)
            {
                throw new KeyNotFoundException($"Contract party with ID {contractPartyId} not found.");
            }
            return _mapper.Map<ContractPartyDto>(contractParty);
        }

        public async Task<IEnumerable<ContractPartyDto>> GetByPersonIdAsync(int personId)
        {
            var contractParties = await _contractPartyRepository.GetAllAsync();
            var filteredContractParties = contractParties.Where(cp => cp.User.Id == personId);
            return _mapper.Map<IEnumerable<ContractPartyDto>>(filteredContractParties);
        }
    }
}   