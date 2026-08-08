using ClosedXML.Excel;
using ToDoList.Application.Commom.Excel;
using ToDoList.Application.Commom.Interfaces;

namespace ToDoList.Infrastructure.Services
{
    public class ExcelReader<T> : IExcelReader<T>
    {
        public async Task<ExcelImportResult<T>> ReadAsync(
            Stream stream,
            int companyId,
            IExcelReaderStrategy<T> strategy,
            CancellationToken cancellationToken
        )
        {
            var result = new ExcelImportResult<T>();

            using var workbook = new XLWorkbook(stream);

            var worksheet = workbook.Worksheets.First();

            return strategy.ExcelImportResult(worksheet, companyId, cancellationToken);
            
        }
    }
}
