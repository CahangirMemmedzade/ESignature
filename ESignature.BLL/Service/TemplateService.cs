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
    public class TemplateService : ITemplateService
    {
        private readonly IGenericRepository<Template> _templateRepository;
        private readonly IMapper _mapper;

        public TemplateService(IGenericRepository<Template> templateRepository, IMapper mapper)
        {
            _templateRepository = templateRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<TemplateDto>> GetAllTemplatesAsync()
        {
            var templates = await _templateRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<TemplateDto>>(templates);    
        }

        public async Task<TemplateDto> GetTemplateByIdAsync(int templateId)
        {
            var template = await _templateRepository.GetByIdAsync(templateId);
            return _mapper.Map<TemplateDto>(template);
        }
    }
}
