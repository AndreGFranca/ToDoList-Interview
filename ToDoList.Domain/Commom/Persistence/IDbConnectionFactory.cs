
using System.Data;

namespace ToDoList.Domain.Commom.Persistence
{
    public interface IDbConnectionFactory
    {
        IDbConnection CreateConnection();
    }
}
