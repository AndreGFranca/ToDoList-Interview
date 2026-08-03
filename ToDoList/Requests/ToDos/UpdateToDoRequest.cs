using System.ComponentModel.DataAnnotations;

namespace ToDoList.Requests.ToDos
{
    public class UpdateToDoRequest
    {
        [MaxLength(255)]
        public string? Title { get; set; }
        [MaxLength(2048)]
        public string? Description { get; set; }
        public bool? IsCompleted { get; set; } = false;
        public bool? IsActive { get; set; }
        public DateTime? InitDate { get; set; }
        public DateTime? CompletedDate { get; set; }
    }
}
