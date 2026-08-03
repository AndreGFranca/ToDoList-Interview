using AutoMapper;
using ToDoList.Application.Companies.Commands;
using ToDoList.Application.Companies.DTOs;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Application.ToDos.Responses;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.Commom.Profiles
{
    public class ToDoProfile : Profile
    {
        public ToDoProfile()
        {
            CreateMap<CreateToDoCommand, ToDo>()
            .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => true))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
            .ForMember(dest => dest.IsCompleted, opt => opt.MapFrom(src => src.IsCompleted))
            .ForMember(dest => dest.PublicId, opt => opt.MapFrom(src => Guid.NewGuid()));

            CreateMap<ToDo, ToDoResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.PublicId));

            CreateMap<ToDo, CompanyDTO>();
        }
    }
}
