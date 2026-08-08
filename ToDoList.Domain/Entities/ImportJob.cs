
using System.ComponentModel.DataAnnotations.Schema;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Domain.Commom.Persistence;

namespace ToDoList.Domain.Entities
{
    [Table("ImportJob")]
    public class ImportJob : BaseAudit
    {
        public Guid Id { get; set; }

        public int CompanyId { get; set; }

        public string FilePath { get; set; } = string.Empty;

        public ImportStatus Status { get; set; }

        public int Total { get; set; }

        public int Processed { get; set; }

        public int Failed { get; set; }

        public int Attempts { get; set; }

        public string? Error { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
