
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Domain.Commom.Persistence;

namespace ToDoList.Domain.Entities
{
    [Table("ToDo")]
    public class ToDo : BaseAudit
    {
        [Key]
        public long ID { get; set; }
        [MaxLength(100)]
        [Required]
        public string Title { get; set; }

        [MaxLength(2048)]
        public string? Description { get; set; }
        //[Required]
        //public bool IsCompleted { get; set; } = false;
        [Required]
        public DateTime DueDate { get; set; }
        [Required]
        public ToDoStatus Status { get; set; }
        [Required]
        public ToDoPriority Priority { get; set; }
        public Guid PublicId { get; set; }
        //public DateTime? InitDate { get; set; }
        //public DateTime? CompletedDate { get; set; }
        [Required]
        
        public int? CompanyId { get; set; }
        public virtual Company? Company { get; set; }
    }
}
