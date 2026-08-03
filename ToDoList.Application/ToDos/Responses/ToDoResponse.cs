using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Application.Companies.DTOs;

namespace ToDoList.Application.ToDos.Responses
{
    public class ToDoResponse
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool? IsCompleted { get; set; } = false;
        public Guid? Id { get; set; }
        //public DateTime? InitDate { get; set; }
        //public DateTime? CompletedDate { get; set; }
        //public int? CompanyID { get; set; }
        //public virtual CompanyDTO? Company { get; set; }
    }
}
