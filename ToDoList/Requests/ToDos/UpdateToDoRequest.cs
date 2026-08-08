using System.ComponentModel.DataAnnotations;
using ToDoList.Domain.Commom.Enums;

namespace ToDoList.Requests.ToDos
{
    public class UpdateToDoRequest
    {
        [MaxLength(100)]
        public string? Title { get; set; }
        [MaxLength(2048)]
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public ToDoStatus? Status { get; set; }
        public ToDoPriority? Priority { get; set; }
        //public bool? IsCompleted { get; set; } = false;
        //public bool? IsActive { get; set; }
        //public DateTime? InitDate { get; set; }
        //public DateTime? CompletedDate { get; set; }
    }
}
