using System.ComponentModel.DataAnnotations;
using ToDoList.Application.Companies.DTOs;
using ToDoList.Domain.Commom.Enums;

namespace ToDoList.Application.ToDos.DTOs
{
    public class ToDoDTO
    {
        public long? ID { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        //public bool? IsCompleted = false;
        public bool? IsActive { get; set; }
        public Guid PublicId { get; set; }
        //public DateTime? InitDate { get; set; }
        //public DateTime? CompletedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public ToDoStatus? Status { get; set; }
        public ToDoPriority? Priority { get; set; }
        public int? CompanyID { get; set; }
        public virtual CompanyDTO? Company { get; set; }
    }
}
