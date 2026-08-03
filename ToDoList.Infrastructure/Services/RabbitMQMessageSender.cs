using RabbitMQ.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Domain.MessageBus;

namespace ToDoList.Infrastructure.Services
{
    public class RabbitMQMessageSender : IMessageBus
    {
        private IRabbitMqConnection _connection;

        public RabbitMQMessageSender(IRabbitMqConnection connection)
        {
            _connection = connection;
        }

        public async Task Send<T>(BaseMessage message, string queueName, CancellationToken cancellationToken) where T : BaseMessage
        {

            using var channel = _connection.Connection.CreateModel();

            channel.QueueDeclare(queue: queueName, false, false, false, arguments: null);

            byte[] body = GetMessageAsByteArray<T>(message);

            channel.BasicPublish(
                exchange: "",
                routingKey: queueName,
                basicProperties: null,
                body: body);
            
        }

        private byte[] GetMessageAsByteArray<T>(BaseMessage message) where T : BaseMessage
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };
            var json = JsonSerializer.Serialize((T)message, options);
            return Encoding.UTF8.GetBytes(json);
        }
    }
}
