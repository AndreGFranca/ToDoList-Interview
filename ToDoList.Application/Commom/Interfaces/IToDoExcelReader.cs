using ToDoList.Domain.Entities;

namespace ToDoList.Application.Commom.Interfaces
{
    public interface IToDoExcelReader
    {
        Task<List<ToDo>> ReadAsync(
            Stream stream,
            int companyId,
            CancellationToken cancellationToken
        );
    }
}
