using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Domain.Entities;

namespace ToDoList.Domain.Interfaces.Repositories
{
    public interface IToDoBulkRepository
    {
        Task BulkInsertAsync(
            IEnumerable<ToDo> todos,
            CancellationToken cancellationToken
        );
    }
}
