
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToDoList.Domain.Commom.Persistence;

namespace ToDoList.Domain.Entities
{
    public class ToDo : BaseAudit
    {
        [Key]
        public long ID { get; set; }
        [MaxLength(256)]
        public string? Title { get; set; }

        [Required]
        [MaxLength(2048)]
        public string Description { get; set; }
        [Required]
        public bool IsCompleted { get; set; } = false;
        public Guid PublicId { get; set; }
        public DateTime? InitDate { get; set; }
        public DateTime? CompletedDate { get; set; }
        public int? CompanyId { get; set; }
        public virtual Company? Company { get; set; }
    }
}
