using System;
using System.Collections.Generic;
using System.Text;
using ESignature.BLL.DTOs;

namespace ESignature.BLL.Service.Interface
{
    public interface ITemplateService
    {
        Task<TemplateDto> GetTemplateByIdAsync(int templateId);
        Task<IEnumerable<TemplateDto>> GetAllTemplatesAsync();
    }
}
