using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.Commom.Enums;

namespace ToDoList.Application.ToDos.Commands
{
    public class UpdateToDoCommand : IRequest<bool>
    {
        public Guid PublicId { get; set; }        
        [MaxLength(100)]
        public string? Title { get; set; }
        [MaxLength(2048)]
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public ToDoStatus? Status { get; set; }
        public ToDoPriority? Priority { get; set; }
        //public bool? IsCompleted { get; set; } = false;
        //public DateTime? InitDate { get; set; }
        //public DateTime? CompletedDate { get; set; }
    }
}
