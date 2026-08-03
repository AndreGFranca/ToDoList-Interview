using AutoMapper;
using AutoMapper.QueryableExtensions;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ToDoList.Application.ToDos.Query;
using ToDoList.Application.ToDos.Responses;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Application.ToDos.Handlers
{
    public class GetToDoByIdQueryHandler : IRequestHandler<GetToDoByIdQuery, ToDoResponse>
    {
        private readonly IRepository<ToDo> _toDoRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentCompany _currentCompany;
        public GetToDoByIdQueryHandler(IMapper mapper, IRepository<ToDo> toDoRepository, ICurrentCompany currentCompany)
        {
            _toDoRepository = toDoRepository;
            _mapper = mapper;
            _currentCompany = currentCompany;

        }
        public async Task<ToDoResponse> Handle(GetToDoByIdQuery request, CancellationToken cancellationToken)
        {
            var todo = await _toDoRepository.Query().AsNoTracking().FirstOrDefaultAsync(a => a.PublicId == request.PublicId && a.IsActive == true && a.CompanyId == _currentCompany.CompanyId);
            if (todo == null)
            {
                return new ToDoResponse();
            }
            return _mapper.Map<ToDoResponse>(todo);
        }
    }
}
