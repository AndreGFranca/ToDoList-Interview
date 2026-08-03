using RabbitMQ.Client;

namespace ToDoList.Application.Commom.Interfaces
{
    public interface IRabbitMqConnection
    {
        IConnection Connection { get; }
        
    }
}
