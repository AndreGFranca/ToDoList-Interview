using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using ToDoList.Application.ToDos.Query;
using ToDoList.Application.ToDos.Responses;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Application.ToDos.Handlers
{
    public class GetToDoByQueryHandler : IRequestHandler<GetToDoQuery, IList<ToDoResponse>>
    {
        private readonly IRepository<ToDo> _toDoRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentCompany _currentCompany;
        public GetToDoByQueryHandler(IMapper mapper, IRepository<ToDo> toDoRepository, ICurrentCompany currentCompany)
        {
            _toDoRepository = toDoRepository;
            _mapper = mapper;
            _currentCompany = currentCompany;

        }
        public async Task<IList<ToDoResponse>> Handle(GetToDoQuery request, CancellationToken cancellationToken)
        {
            var query = _toDoRepository.Query();
            if (!string.IsNullOrEmpty(request.Title))
            {
                query = query.Where(a => a.Title.Contains(request.Title));
            }
            if (!string.IsNullOrEmpty(request.Description))
            {
                query = query.Where(a => a.Description.Contains(request.Description));
            }
            if (!string.IsNullOrEmpty(request.Description))
            {
                var isCompleted = request.Description.ToUpper().Equals("TRUE");
                query = query.Where(a => a.IsCompleted == isCompleted);
            }
            if (request.Id != null)
            {
                query = query.Where(a => a.PublicId == request.Id);
            }            
            var result = await query.Where(a => a.CompanyId == _currentCompany.CompanyId && a.IsActive == true).Skip(request.PageSize * (request.Page - 1)).Take(request.PageSize).AsNoTracking().ToListAsync();
            if(result.Count == 0)
                return new List<ToDoResponse>();
            return _mapper.Map<IList<ToDoResponse>>(result);
            
        }
    }
}
