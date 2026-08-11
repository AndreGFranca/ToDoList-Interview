using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
//using Serilog;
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
            builder.Services.AddInfrastructure(builder.Configuration);
            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddAutoMapper(options => { }, AppDomain.CurrentDomain.GetAssemblies());
            builder.Services.AddMediatR(
            cfg => cfg.RegisterServicesFromAssembly(
                    typeof(CreateCompanyHandler).Assembly
                )
            );

            builder.Services
                    .AddAuthentication("ApiKey")
                    .AddScheme<AuthenticationSchemeOptions, ApiKeyAuthenticationHandler>(
                        "ApiKey",
                        options => { }
                    );

            builder.Services.AddAuthorization();
            //builder.Services.AddHttpContextAccessor();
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

            builder.Logging.AddOpenTelemetry(logging =>
            {
                logging.IncludeFormattedMessage = true;
                logging.IncludeScopes = true;

                logging.SetResourceBuilder(
                    ResourceBuilder.CreateDefault()
                        .AddService("todolist"));

                logging.AddOtlpExporter();
            });
            //builder.Host.UseSerilog((context, configuration) =>
            //    configuration.ReadFrom.Configuration(context.Configuration));

            var otelEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") ?? "http://localhost:4317";
            builder.Services
                .AddOpenTelemetry()
                .ConfigureResource(resource =>
                    resource.AddService("todolist"))

                .WithMetrics(metrics =>
                {
                    metrics
                        //.AddMeter("ToDoList.Api")
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()                        
                        .AddRuntimeInstrumentation()
                        .AddOtlpExporter(otlpOptions =>
                        {// Lê diretamente da variável de ambiente configurada no Dockervar
                            otlpOptions.Endpoint = new Uri("http://otel-collector:4318/v1/metrics");
                            otlpOptions.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
                            //otlpOptions.Endpoint = new Uri("http://otel-collector:4318/v1/metrics");
                            //otlpOptions.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
                        });
                })
                .WithTracing(tracing =>
                {
                    tracing
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddSqlClientInstrumentation()
                        .AddRedisInstrumentation()
                        .AddOtlpExporter(otlpOptions =>
                        {// Lê diretamente da variável de ambiente configurada no Dockervar
                            otlpOptions.Endpoint = new Uri("http://otel-collector:4318/v1/traces");
                            otlpOptions.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
                        });
                }).WithLogging( logging =>
                {
                    logging
                        .AddOtlpExporter(otlpOptions =>
                        {// Lê diretamente da variável de ambiente configurada no Dockervar
                            otlpOptions.Endpoint = new Uri("http://otel-collector:4318/v1/logs");
                            otlpOptions.Protocol = OpenTelemetry.Exporter.OtlpExportProtocol.HttpProtobuf;
                        });
                }
                    
                );
            //    var serviceName = "minha-aplicacao-net6";
            //builder.Services.AddOpenTelemetryMetrics(options 
            //    => options.SetResourceBuilder(ResourceBuilder.CreateDefault().AddService(serviceName)).
            //    AddAspNetCoreInstrumentation() // Coleta requisições HTTP (latência, status code)
            //                                   .AddRuntimeInstrumentation()    // Coleta CPU, Memória, Threads e GC do .NET 6
            //                                   .AddOtlpExporter(otlpOptions =>{// Lê diretamente da variável de ambiente configurada no Dockervar
            //                                                                   otelEndpoint = Environment.GetEnvironmentVariable("OTEL_EXPORTER_OTLP_ENDPOINT") ?? "http://localhost:4317";
            //                                                                   otlpOptions.Endpoint = new Uri(otelEndpoint);
            //                                   }));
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
