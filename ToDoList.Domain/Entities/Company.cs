using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToDoList.Domain.Commom.Persistence;

namespace ToDoList.Domain.Entities
{
    [Table("Company")]
    public class Company : BaseAudit
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(256)]
        public string Name { get; set; }
        [MaxLength(32)]
        public string? CNPJ { get; set; }
        public virtual List<ApiKey> ApiKeys { get; set; } = new();
        public virtual List<ToDo> ToDos { get; set; } = new();
        
    }
}
