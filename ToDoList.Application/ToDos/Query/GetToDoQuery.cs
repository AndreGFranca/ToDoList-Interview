
using MediatR;
using System.ComponentModel.DataAnnotations;
using ToDoList.Application.ToDos.Responses;

namespace ToDoList.Application.ToDos.Query
{
    public class GetToDoQuery : IRequest<IList<ToDoResponse>>
    {
        [Range(1,100)]
        public int PageSize { get; set; } = 100;
        [Range(1, int.MaxValue)]
        public int Page { get; set; } = 1;
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? IsCompleted { get; set; }
        public Guid? Id { get; set; }
    }
}
