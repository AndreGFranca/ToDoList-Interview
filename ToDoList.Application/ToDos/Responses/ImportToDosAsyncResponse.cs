using ToDoList.Domain.Commom.Enums;

namespace ToDoList.Application.ToDos.Responses
{
    public class ImportToDosAsyncResponse
    {
        public Guid ImportId { get; set; }
        public ImportStatus Status { get; set; }
    }
}
