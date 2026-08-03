using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Application.ToDos.Handlers
{
    public class UpdateToDoCommandHandler : IRequestHandler<UpdateToDoCommand, ToDoDTO>
    {
        private readonly IRepository<ToDo> _toDoRepository;
        private readonly IMapper _mapper;
        public UpdateToDoCommandHandler(IMapper mapper, IRepository<ToDo> toDoRepository)
        {
            _toDoRepository = toDoRepository;
            _mapper = mapper;

        }
        public async Task<ToDoDTO> Handle(UpdateToDoCommand request, CancellationToken cancellationToken)
        {
            var entity = await _toDoRepository.Query().FirstOrDefaultAsync(a => a.PublicId == request.PublicId);
            if (entity == null)
            { 
                throw new Exception("Tarefa não encontrada!");
            }

            entity.Title = request.Title;
            entity.Description = request.Description ?? entity.Description;
            //entity.InitDate = request.InitDate; 
            //entity.CompletedDate = request.CompletedDate;
            entity.IsCompleted = request.IsCompleted ?? entity.IsCompleted;

            await _toDoRepository.UpdateAsync(entity!);

            return _mapper.Map<ToDoDTO>(entity);
        }
    }
}
