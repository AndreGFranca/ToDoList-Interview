using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Application.ToDos.Handlers
{
    public class DeleteToDoCommandHandler : IRequestHandler<DeleteToDoCommand, bool>
    {
        private readonly IRepository<ToDo> _toDoRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentCompany _currentCompany;
        public DeleteToDoCommandHandler(IMapper mapper, IRepository<ToDo> toDoRepository, ICurrentCompany currentCompany)
        {
            _toDoRepository = toDoRepository;
            _mapper = mapper;
            _currentCompany = currentCompany;

        }
        public async Task<bool> Handle(DeleteToDoCommand request, CancellationToken cancellationToken)
        {
            var todo = await _toDoRepository.Query().FirstOrDefaultAsync(a => a.PublicId == request.PublicId && a.IsActive == true && a.CompanyId == _currentCompany.CompanyId);
            if (todo == null)
                return false;
            await _toDoRepository.DeleteAsync(todo);
            return true;
        }
    }
}
