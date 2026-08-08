
using ToDoList.Application.Commom.Excel;

namespace ToDoList.Application.Commom.Interfaces
{
    public interface IExcelReader<T>
    {
        Task<ExcelImportResult<T>> ReadAsync(
            Stream stream,
            int companyId,
            IExcelReaderStrategy<T> strategy,
            CancellationToken cancellationToken
        );
    }
}
