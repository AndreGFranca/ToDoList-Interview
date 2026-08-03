using MediatR;

namespace ToDoList.Application.ToDos.Commands
{
    public class CompleteToDoCommand : IRequest<bool>
    {
        public Guid PublicId { get; set; }
    }
}
