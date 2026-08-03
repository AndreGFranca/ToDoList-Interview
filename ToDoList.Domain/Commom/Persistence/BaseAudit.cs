using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Domain.Commom.Persistence
{
    public class BaseAudit
    {
        [Required]        
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifyAt { get; set; }
        public bool IsActive { get; set; }
    }
}
