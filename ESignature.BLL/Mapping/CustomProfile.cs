using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;
using AutoMapper;
using ESignature.BLL.Dto;
using ESignature.BLL.DTOs;
using ESignature.DAL.Entities;

namespace ESignature.BLL.Mapping
{
    public class CustomProfile : Profile
    {
        public CustomProfile()
        { 
            CreateMap<ContractDto, ContractDto>().ReverseMap();
            CreateMap<ContractPartyDto, ContractPartyDto>().ReverseMap();
            CreateMap<DocumentDto, DocumentDto>().ReverseMap();
            CreateMap<SignatureDto, SignatureDto>().ReverseMap();
            CreateMap<TemplateDto, TemplateDto>().ReverseMap();

            CreateMap<FizikiPerson , FizikiPersonDto>().ReverseMap();
            CreateMap<HuquqiPerson , HuquqiPersonDto>().ReverseMap();
        }
    }
}
