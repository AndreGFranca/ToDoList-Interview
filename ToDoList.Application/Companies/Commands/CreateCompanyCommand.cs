using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Application.Companies.DTOs;

namespace ToDoList.Application.Companies.Commands
{
    public class CreateCompanyCommand : IRequest<CompanyDTO>
    {
        public string Name { get; set; }
        public string? CNPJ { get; set; }
    }
}
