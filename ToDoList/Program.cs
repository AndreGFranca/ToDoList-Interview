using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using StackExchange.Redis;
using System.Reflection;
using ToDoList.Application.Auth;
using ToDoList.Application.Commom;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.Companies.Handlers;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.MessageBus;
using ToDoList.Domain.Services;
using ToDoList.Infrastructure.Configuration;
using ToDoList.Infrastructure.Persistence;
using ToDoList.Infrastructure.Repositories;
using ToDoList.Infrastructure.Services;

namespace ToDoList
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var connectionString = builder.Configuration.GetConnectionString("api-db");

            builder.Services.AddDbContext<IApplicationDbContext, ApplicationDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });
            builder.Services.AddAutoMapper(options => { }, AppDomain.CurrentDomain.GetAssemblies());
            builder.Services.AddMediatR(
            cfg => cfg.RegisterServicesFromAssembly(
                    typeof(CreateCompanyHandler).Assembly
                )
            );
            
            var redisConnection =
                builder.Configuration["Redis:ConnectionString"]
                ?? throw new InvalidOperationException(
                    "Redis connection string não configurada.");
            builder.Services.Configure<RabbitMqSettings>(
                builder.Configuration.GetSection("RabbitMQ")
            );
            builder.Services.AddSingleton<IRabbitMqConnection, RabbitMqConnection>();

            //builder.Services.AddSingleton<IConnectionMultiplexer>(
            //    ConnectionMultiplexer.Connect(redisConnection));

            builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
            builder.Services
                    .AddAuthentication("ApiKey")
                    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
                        "ApiKey",
                        options => { }
                    );

            builder.Services.AddScoped<IMessageBus, RabbitMQMessageSender>();
            builder.Services.AddAuthorization();
            builder.Services.AddHttpContextAccessor();
            //builder.Services.AddScoped<IRedisCacheService, RedisCacheService>();
            builder.Services.AddScoped<IFileStorage, LocalFileStorage>();

            builder.Services.AddScoped<IApiKeyService, ApiKeyService>();
            builder.Services.AddScoped<ICurrentCompany, CurrentCompany>();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "ToDo API", Version = "v1" });

                c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Description = "Insira sua API Key diretamente no campo abaixo. Exemplo: abc123xyz",
                    Name = "X-API-KEY",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "ApiKeyScheme"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "ApiKey"
                            }
                        },
                        new string[] { }
                    }
                });
            });
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }


            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider
                    .GetRequiredService<ApplicationDbContext>();

                var retries = 10;

                while (retries > 0)
                {
                    try
                    {
                        if (context.Database.IsRelational())
                        {
                            context.Database.Migrate();
                        }
                        //context.Database.Migrate();
                        break;
                    }
                    catch (Exception ex)
                    {
                        retries--;

                        Console.WriteLine(
                            $"Banco ainda não disponível. Tentativas restantes: {retries}"
                        );

                        if (retries == 0)
                            throw;

                        Thread.Sleep(TimeSpan.FromSeconds(3));
                    }
                }
            }

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
