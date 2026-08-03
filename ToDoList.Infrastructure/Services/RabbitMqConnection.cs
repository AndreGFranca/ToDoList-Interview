
using Castle.Core.Logging;
using DocumentFormat.OpenXml.InkML;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using RabbitMQ.Client;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Infrastructure.Configuration;

namespace ToDoList.Infrastructure.Services
{
    public class RabbitMqConnection : IRabbitMqConnection
    {
        public IConnection Connection { get; }

        public RabbitMqConnection(
            IOptions<RabbitMqSettings> settings,
            ILogger<RabbitMqConnection> logger)
        {
            var config = settings.Value;

            var factory = new ConnectionFactory
            {
                HostName = config.Host,
                Port = config.Port,
                UserName = config.Username,
                Password = config.Password,
                DispatchConsumersAsync = true
            };

            const int maxRetries = 10;

            for (var attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    logger.LogInformation(
                        "Tentando conectar ao RabbitMQ. Tentativa {Attempt}/{MaxRetries}",
                        attempt,
                        maxRetries);

                    Connection = factory.CreateConnection();

                    logger.LogInformation(
                        "Conectado ao RabbitMQ.");

                    return;
                }
                catch (Exception ex)
                {
                    logger.LogWarning(
                        ex,
                        "RabbitMQ ainda não está disponível.");

                    if (attempt == maxRetries)
                        throw;

                    Thread.Sleep(TimeSpan.FromSeconds(3));
                }
            }

            throw new InvalidOperationException(
                "Não foi possível conectar ao RabbitMQ.");

        }

    }
}

