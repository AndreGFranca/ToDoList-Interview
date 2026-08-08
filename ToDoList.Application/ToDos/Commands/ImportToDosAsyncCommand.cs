using MediatR;
using Microsoft.AspNetCore.Http;
using ToDoList.Application.ToDos.Responses;

namespace ToDoList.Application.ToDos.Commands
{
    public class ImportToDosAsyncCommand : IRequest<ImportToDosAsyncResponse>
    {
        public IFormFile? File { get; set; }
    }
}
