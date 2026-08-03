using AutoMapper;
using ToDoList.Application.Companies.Commands;
using ToDoList.Application.Companies.DTOs;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.Commom.Profiles
{
    public class CompanyProfile : Profile
    {

        public CompanyProfile()
        {
            CreateMap<CreateCompanyCommand, Company>()
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));
            ;            
            
            CreateMap<Company, CompanyDTO>();
        }
    }
}
