using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using ToDoList.Application.Commom;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Domain.Messages;
using ToDoList.Infrastructure.Workers;

namespace ToDoList.Worker
{
    public class Worker : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IRabbitMqConnection _rabbitMq;
        private readonly ILogger<Worker> _logger;

        private IModel? _channel;

        public Worker(
            IServiceScopeFactory scopeFactory,
            IRabbitMqConnection rabbitMq,
            ILogger<Worker> logger)
        {
            _scopeFactory = scopeFactory;
            _rabbitMq = rabbitMq;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _channel = _rabbitMq.Connection.CreateModel();

            _channel.QueueDeclare(
                queue: RabbitMqQueues.ImportToDos,
                durable: false,
                exclusive: false,
                autoDelete: false);

            _channel.BasicQos(
                prefetchSize: 0,
                prefetchCount: 1,
                global: false);

            var consumer = new AsyncEventingBasicConsumer(
                _channel);

            consumer.Received += async (_, args) =>
            {
                _logger.LogInformation(
                        "teste...");
                await ProcessMessageAsync(
                    args,
                    stoppingToken);
            };

            _channel.BasicConsume(
                queue: RabbitMqQueues.ImportToDos,
                autoAck: false,
                consumer: consumer);

            _logger.LogInformation(
                "Worker aguardando mensagens...");

            try
            {
                await Task.Delay(
                    Timeout.Infinite,
                    stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // Aplicação sendo encerrada.
            }
        }

        private async Task ProcessMessageAsync(
            BasicDeliverEventArgs args,
            CancellationToken cancellationToken)
        {
            try
            {
                var json = Encoding.UTF8.GetString(
                    args.Body.ToArray());

                var message =
                    JsonSerializer.Deserialize<ImportToDosMessage>(
                        json);

                if (message == null)
                {
                    _logger.LogError(
                        "Mensagem inválida recebida.");

                    _channel!.BasicNack(
                        args.DeliveryTag,
                        false,
                        false);

                    return;
                }

                _logger.LogInformation(
                    "Processando importação {ImportId}",
                    message.Id);

                // Cria um scope para esta mensagem
                using var scope =
                    _scopeFactory.CreateScope();

                var consumer =
                    scope.ServiceProvider
                        .GetRequiredService<ImportToDosConsumer>();

                await consumer.ProcessAsync(
                    message,
                    cancellationToken);

                // ACK
                _channel!.BasicAck(
                    args.DeliveryTag,
                    false);

                _logger.LogInformation(
                    "Importação {ImportId} processada.",
                    message.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Erro ao processar mensagem.");

                // Recoloca na fila
                _channel!.BasicNack(
                    args.DeliveryTag,
                    false,
                    true);
            }
        }

        public override void Dispose()
        {
            _channel?.Close();
            _channel?.Dispose();

            base.Dispose();
        }
    }
}
