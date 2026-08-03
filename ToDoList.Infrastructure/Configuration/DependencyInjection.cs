using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Domain.Interfaces.Repositories;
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

            services.AddScoped<IFileStorage, LocalFileStorage>();

            services.AddScoped<IToDoExcelReader, ToDoExcelReader>();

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
            services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();
            services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

            return services;
        }
    }
}
