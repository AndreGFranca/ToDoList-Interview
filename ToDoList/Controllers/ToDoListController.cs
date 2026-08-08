using Castle.Core.Internal;
using DocumentFormat.OpenXml.Vml.Office;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Application.ToDos.Query;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Requests.ToDos;

namespace ToDoList.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class ToDoListController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ToDoListController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> CreateToDo(CreateToDoCommand command)
        {
            try
            {
                var toDoId = await _mediator.Send(command);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = toDoId },
                    new
                    {
                        Id = toDoId,
                        Message = "Tarefa criada com sucesso."
                    });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateToDo(string id, UpdateToDoRequest request)
        {
            try
            {
                var command = new UpdateToDoCommand()
                {
                    PublicId = Guid.Parse(id),
                    Title = request.Title,
                    Description = request.Description,
                    DueDate = request.DueDate,
                    Status = request.Status,
                    Priority = request.Priority
                };

                var toDoId = await _mediator.Send(command);

                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(string id)
        {
            try
            {
                var command = new GetToDoByIdQuery()
                {
                    PublicId = Guid.Parse(id)
                };

                var toDo = await _mediator.Send(command);
                if (toDo.Id == null)
                {
                    return NotFound();
                }
                return Ok(toDo);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetToDos([FromQuery] GetToDoQuery request)
        {
            try
            {
                var toDoList = await _mediator.Send(request);
                return Ok(toDoList);
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }

        //[HttpPost("import-async")]        

        //public async Task<IActionResult> UploadToDosAsync([FromForm] ImportToDosRequest request)
        //{
        //    try
        //    {
        //        if (request.File == null || request.File.Length == 0)
        //            return BadRequest("Arquivo não informado.");

        //        var command = new ImportToDosAsyncCommand
        //        {
        //            File = request.File
        //        };

        //        var result = await _mediator.Send(command);

        //        return Ok(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        return BadRequest(new
        //        {
        //            Message = ex.Message
        //        });
        //    }
        //}

        [HttpPost("import")]

        public async Task<IActionResult> UploadToDos([FromForm] ImportToDosRequest request)
        {
            try
            {
                if (request.File == null || request.File.Length == 0)
                    return BadRequest("Arquivo não informado.");

                var command = new ImportToDosCommand
                {
                    File = request.File
                };

                var result = await _mediator.Send(command);

                return Ok(new { OK = result.Items.Count, NOK = result.Errors});
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteById(string id)
        {
            try
            {
                var command = new DeleteToDoCommand
                {
                    PublicId = Guid.Parse(id)
                };
                var result = await _mediator.Send(command);
                if (!result)
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }
        [HttpPost("complete-to-do/{id}")]
        public async Task<IActionResult> CompleteToDo(string id)
        {
            try
            {
                var command = new CompleteToDoCommand
                {
                    PublicId = Guid.Parse(id)
                };
                var result = await _mediator.Send(command);
                if (!result)
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message
                });
            }
        }
    }
}
