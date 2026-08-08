using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Application.Companies.DTOs;
using ToDoList.Domain.Commom.Enums;

namespace ToDoList.Application.ToDos.Responses
{
    public class ToDoResponse
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public ToDoStatus? Status { get; set; }
        public ToDoPriority? Priority { get; set; }
        public Guid? Id { get; set; }
        //public DateTime? InitDate { get; set; }
        //public DateTime? CompletedDate { get; set; }
        //public int? CompanyID { get; set; }
        //public virtual CompanyDTO? Company { get; set; }
    }
}
