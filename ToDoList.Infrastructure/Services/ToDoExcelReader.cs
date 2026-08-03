using ClosedXML.Excel;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Domain.Entities;

namespace ToDoList.Infrastructure.Services
{
    public class ToDoExcelReader : IToDoExcelReader
    {
        public async Task<List<ToDo>> ReadAsync(
            Stream stream,
            int companyId,
            CancellationToken cancellationToken
        )
        {
            var todos = new List<ToDo>();

            using var workbook = new XLWorkbook(stream);

            var worksheet = workbook.Worksheets.First();

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                cancellationToken.ThrowIfCancellationRequested();

                var todo = new ToDo
                {
                    Title = row.Cell(1)?.GetString() ?? null,
                    Description = row.Cell(2).GetString(),
                    IsCompleted = false,
                    PublicId = Guid.NewGuid(),
                    CompanyId = companyId,
                    IsActive = true,
                    CreatedAt = DateTime.Now
                };

                todos.Add(todo);
            }

            return todos;
        }
    }
}
