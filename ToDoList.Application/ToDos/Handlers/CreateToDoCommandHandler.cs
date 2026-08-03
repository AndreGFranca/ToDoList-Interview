using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Application.Commom;
using ToDoList.Application.Companies.DTOs;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Application.ToDos.Handlers
{
    public class CreateToDoCommandHandler : IRequestHandler<CreateToDoCommand, ToDoDTO>
    {
        private readonly IRepository<ToDo> _toDoRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentCompany _currentCompany;
        public CreateToDoCommandHandler(IMapper mapper, IRepository<ToDo> toDoRepository, ICurrentCompany currentCompany)
        {
            _toDoRepository = toDoRepository;
            _mapper = mapper;
            _currentCompany = currentCompany;

        }
        public async Task<ToDoDTO> Handle(CreateToDoCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<ToDo>(request);

            entity.CompanyId= _currentCompany.CompanyId;

            var toDo = await _toDoRepository.AddAsync(entity);

            return _mapper.Map<ToDoDTO>(toDo);
        }
    }
}
