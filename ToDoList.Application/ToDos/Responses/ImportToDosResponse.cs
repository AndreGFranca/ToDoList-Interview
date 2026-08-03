using ToDoList.Domain.Commom.Enums;

namespace ToDoList.Application.ToDos.Responses
{
    public class ImportToDosResponse
    {
        public Guid ImportId { get; set; }
        public ImportStatus Status { get; set; }
    }
}
