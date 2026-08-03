using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Domain.MessageBus;

namespace ToDoList.Domain.Messages
{
    public class ImportToDosMessage: BaseMessage
    {
        public int CompanyId { get; set; }

        public string FilePath { get; set; } = string.Empty;
    }
}
