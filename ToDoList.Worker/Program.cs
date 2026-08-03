using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ToDoList.Infrastructure;
using ToDoList.Infrastructure.Configuration;
using ToDoList.Infrastructure.Workers;

namespace ToDoList.Worker
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var builder = Host.CreateDefaultBuilder(args);
            builder.ConfigureServices((context, services) =>
            {
                services.AddInfrastructure(
                    context.Configuration);
                services.AddScoped<ImportToDosConsumer>();
                services.AddHostedService<Worker>();
            });
            var host = builder.Build();

            host.Run();
        }
    }
}
