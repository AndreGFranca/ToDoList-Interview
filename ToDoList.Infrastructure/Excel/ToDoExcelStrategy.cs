using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Application.Commom.Excel;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Domain.Commom.Excel;
using ToDoList.Domain.Entities;

namespace ToDoList.Infrastructure.Excel
{
    public class ToDoExcelStrategy : IExcelReaderStrategy<ToDo>
    {
        public ExcelImportResult<ToDo> ExcelImportResult(IXLWorksheet worksheet, int? companyId, CancellationToken? cancellationToken)
        {
            var result = new ExcelImportResult<ToDo>();

            foreach (var row in worksheet.RowsUsed().Skip(1))
            {
                cancellationToken?.ThrowIfCancellationRequested();

                var errors = new List<ExcelValidationError>();
                var rowNumber = row.RowNumber();
                var title = row.Cell(1).GetString();

                if (string.IsNullOrWhiteSpace(title))
                {
                    errors.Add(new ExcelValidationError
                    {
                        Row = row.RowNumber(),
                        Column = "Title",
                        Message = "Título é obrigatório."
                    });
                }

                if (!row.Cell(3).TryGetValue<DateTime>(out var dueDate))
                {
                    errors.Add(new ExcelValidationError
                    {
                        Row = rowNumber,
                        Column = "DueDate",
                        Message = "Data inválida."
                    });
                }
                else if (dueDate <= DateTime.UtcNow.Date)
                {
                    errors.Add(new ExcelValidationError
                    {
                        Row = rowNumber,
                        Column = "DueDate",
                        Message = "Tarefa Vencida."
                    });
                }
                if (!row.Cell(4).TryGetValue<byte>(out var priority))
                {
                    errors.Add(new ExcelValidationError
                    {
                        Row = rowNumber,
                        Column = "Priority",
                        Message = "Prioridade inválida."
                    });
                }
                if (!Enum.IsDefined(typeof(ToDoPriority), priority))
                {
                    errors.Add(new ExcelValidationError
                    {
                        Row = rowNumber,
                        Column = "Priority",
                        Message = "Prioridade inexistente."
                    });
                }
                if (errors.Any())
                {
                    result.Errors.AddRange(errors);
                    continue;
                }

                var todo = new ToDo
                {
                    Title = title,
                    Description = row.Cell(2).GetString(),
                    Status = ToDoStatus.Pendente,
                    DueDate = dueDate,
                    Priority = (ToDoPriority)priority,
                    PublicId = Guid.NewGuid(),
                    CompanyId = companyId,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                result.Items.Add(todo);
            }

            return result;
        }
    }
}
