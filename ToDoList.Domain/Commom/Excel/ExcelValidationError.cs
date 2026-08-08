
namespace ToDoList.Domain.Commom.Excel
{
    public class ExcelValidationError
    {
        public int Row { get; set; }

        public string Column { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}
