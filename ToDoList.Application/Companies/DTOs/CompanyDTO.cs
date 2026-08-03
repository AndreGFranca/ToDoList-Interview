using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Application.Companies.DTOs
{
    public class CompanyDTO
    {
        public int? Id { get; set; }
        public string? Name { get; set; }
        public string? CNPJ { get; set; }
        public DateTime? CreatedDate { get; set; }
        public bool? IsActive { get; set; }
        public string? ApiKey { get; set; }
    }
}
