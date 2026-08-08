using ClosedXML.Excel;
using ToDoList.Application.Commom.Excel;

namespace ToDoList.Application.Commom.Interfaces
{
    public interface IExcelReaderStrategy<T>
    {
        ExcelImportResult<T> ExcelImportResult(IXLWorksheet worksheet, int? companyId ,CancellationToken? cancellationToken);
    }
}