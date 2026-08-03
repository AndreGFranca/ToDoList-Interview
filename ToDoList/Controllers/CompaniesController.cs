using MediatR;
using Microsoft.AspNetCore.Mvc;
using ToDoList.Application.Companies.Commands;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace ToDoList.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CompaniesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CompaniesController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        public async Task<IActionResult> CreateCompany(CreateCompanyCommand command)
        {
            try
            {
                var newCompany = await _mediator.Send(command);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = newCompany.Id },
                    new
                    {
                        Id = newCompany.Id,
                        ApiKey = newCompany.ApiKey,
                        Message = "Empresa criada com sucesso."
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

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int companyId)
        {
            return Ok();
        }

    }
}
