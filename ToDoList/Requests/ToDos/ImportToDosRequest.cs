namespace ToDoList.Requests.ToDos
{
    public class ImportToDosRequest
    {
        public IFormFile File { get; set; } = null!;
    }
}
