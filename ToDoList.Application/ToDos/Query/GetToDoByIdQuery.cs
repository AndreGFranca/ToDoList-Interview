using MediatR;
using ToDoList.Application.ToDos.Responses;

namespace ToDoList.Application.ToDos.Query
{
    public class GetToDoByIdQuery : IRequest<ToDoResponse>
    {
        public Guid PublicId { get; set; }
    }
}
