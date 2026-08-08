using ToDoList.Domain.Commom.Excel;

namespace ToDoList.Application.Commom.Excel
{
    public class ExcelImportResult<T>
    {
        public List<T> Items { get; set; } = new();
        public List<ExcelValidationError> Errors { get; set; } = new();

        public bool IsValid => Errors.Count == 0;
    }
}
