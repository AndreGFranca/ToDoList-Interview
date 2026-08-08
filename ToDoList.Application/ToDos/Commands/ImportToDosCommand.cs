using MediatR;
using Microsoft.AspNetCore.Http;
using ToDoList.Application.Commom.Excel;
using ToDoList.Application.ToDos.Responses;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.ToDos.Commands
{
    public class ImportToDosCommand : IRequest<ExcelImportResult<ToDo>>
    {
        public IFormFile? File { get; set; }
    }
}

