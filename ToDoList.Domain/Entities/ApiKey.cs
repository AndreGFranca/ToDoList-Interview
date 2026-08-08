using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ToDoList.Domain.Commom.Persistence;

namespace ToDoList.Domain.Entities
{
    [Table("ApiKey")]
    public class ApiKey : BaseAudit
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(64)]        
        public string KeyHash { get; set; }
        public int CompanyId { get; set; }
        public virtual Company? Company { get; set; }        
    }
}
