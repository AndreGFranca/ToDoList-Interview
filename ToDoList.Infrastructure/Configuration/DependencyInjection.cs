using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System.Reflection.Emit;
using ToDoList.Application.Commom;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Commom.Persistence;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.MessageBus;
using ToDoList.Domain.Services;
using ToDoList.Infrastructure.Excel;
using ToDoList.Infrastructure.Persistence;
using ToDoList.Infrastructure.Repositories;
using ToDoList.Infrastructure.Services;
using ToDoList.Infrastructure.Workers;

namespace ToDoList.Infrastructure.Configuration
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(
                    configuration.GetConnectionString(
                        "api-db"));

            });
            var redisConnection =
                configuration["Redis:ConnectionString"]
                ?? throw new InvalidOperationException(
                    "Redis connection string não configurada.");

            services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
            services.AddSingleton<IConnectionMultiplexer>(
                ConnectionMultiplexer.Connect(redisConnection));



            services.AddScoped<IRedisCacheService, RedisCacheService>();

            services.AddScoped<IFileStorage, LocalFileStorage>();

            services.AddScoped<IFileStorage, LocalFileStorage>();

            services.AddScoped(typeof(IExcelReader<>), typeof(ExcelReader<>));

            services.AddScoped<IExcelReaderStrategy<ToDo>, ToDoExcelStrategy>();

            services.AddScoped<IToDoBulkRepository, ToDoBulkRepository>();


            services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            var rabbitConf = configuration.GetSection("RabbitMQ");

            services.Configure<RabbitMqSettings>(
                a =>
                {
                    a.Host = rabbitConf["Host"];
                    a.Port = int.Parse(rabbitConf["Port"]);
                    a.Username = rabbitConf["Username"];
                    a.Password = rabbitConf["Password"];
                }
            );

            services.AddScoped<IMessageBus, RabbitMQMessageSender>();
            services.AddScoped<IApplicationDbContext, ApplicationDbContext>();
            services.AddScoped<IDbConnectionFactory, SqlConnectionFactory>();
            services.AddScoped<IFileStorage, LocalFileStorage>();

            services.AddScoped<IApiKeyService, ApiKeyService>();
            services.AddScoped<ICurrentCompany, CurrentCompany>();


            services.AddHttpContextAccessor();

            return services;
        }
    }
}
