using Dapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.ToDos.Query;
using ToDoList.Application.ToDos.Responses;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Commom.Cache;
using ToDoList.Domain.Commom.Persistence;

namespace ToDoList.Application.ToDos.Handlers;

public class GetToDoQueryHandler
    : IRequestHandler<GetToDoQuery, IEnumerable<ToDoResponse>>
{
    private readonly ICurrentCompany _currentCompany;
    private readonly ILogger<GetToDoQueryHandler> _logger;
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly IRedisCacheService _redisCacheService;
    private readonly TimeSpan ttl = new TimeSpan(hours: 0, minutes: 10, seconds: 0);
    private const string BaseSql = @"
        SELECT
            Title,
            Description,
            PublicId AS Id,
            DueDate,
            Status,
            Priority,
            CompanyId,
            CreatedAt,
            ModifyAt,
            IsActive
        FROM dbo.ToDo
        WHERE CompanyId = @CompanyId
          AND IsActive = 1
    ";

    public GetToDoQueryHandler(
        ILogger<GetToDoQueryHandler> logger,
        IDbConnectionFactory connectionFactory,
        IRedisCacheService redisCacheService,
        ICurrentCompany currentCompany)
    {
        _logger = logger;
        _connectionFactory = connectionFactory;
        _currentCompany = currentCompany;
        _redisCacheService = redisCacheService;
    }

    public async Task<IEnumerable<ToDoResponse>> Handle(
        GetToDoQuery request,
        CancellationToken cancellationToken)
    {
        var parameters = new
        {
            Title = string.IsNullOrWhiteSpace(request.Title) ? null : $"%{request.Title}%",
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : $"%{request.Description}%",
            Status = request.Status,
            Priority = request.Priority,
            PublicId = request.Id,
            StartDueDate = request.StartDueDate,
            EndDueDate = request.EndDueDate,
            CompanyId = _currentCompany.CompanyId,

            Offset = request.PageSize * (request.Page - 1),
            PageSize = request.PageSize
        };

        var filterJson = JsonSerializer.Serialize(parameters);

        var hash = Convert.ToHexString(
            SHA256.HashData(
                Encoding.UTF8.GetBytes(filterJson)));

        var version = await _redisCacheService.GetAsync<long>(RedisKeys.CompanyVersion(_currentCompany.CompanyId));

        var cache = await _redisCacheService.GetAsync<IEnumerable<ToDoResponse>>(RedisKeys.TodoList(_currentCompany.CompanyId, hash, version));
        if (cache != null)
        {
            _logger.LogInformation("Retornando {counnt} Tarefas", cache.Count());
            return cache;
        }
        var sql = new StringBuilder(BaseSql);

        if (!string.IsNullOrWhiteSpace(request.Title))
            sql.Append(" AND Title LIKE @Title");

        if (!string.IsNullOrWhiteSpace(request.Description))
            sql.Append(" AND Description LIKE @Description");

        if (request.Status.HasValue)
            sql.Append(" AND Status = @Status");

        if (request.Priority.HasValue)
            sql.Append(" AND Priority = @Priority");

        if (request.Id.HasValue)
            sql.Append(" AND PublicId = @PublicId");

        if (request.StartDueDate.HasValue)
            sql.Append(" AND DueDate >= @StartDueDate");

        if (request.EndDueDate.HasValue)
            sql.Append(" AND DueDate <= @EndDueDate");

        sql.Append(@"
                ORDER BY CreatedAt DESC
                OFFSET @Offset ROWS
                FETCH NEXT @PageSize ROWS ONLY
        ");



        try
        {
            using var connection = _connectionFactory.CreateConnection();
            var result = await connection.QueryAsync<ToDoResponse>(
                new CommandDefinition(
                    sql.ToString(),
                    parameters,
                    cancellationToken: cancellationToken));

            await _redisCacheService.SetAsync<IEnumerable<ToDoResponse>>(RedisKeys.TodoList(_currentCompany.CompanyId, hash, version), result, expiration: ttl);
            _logger.LogInformation("Retornando {counnt} Tarefas", result.Count());
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Erro ao consultar tarefas da empresa {CompanyId}",
                _currentCompany.CompanyId);

            throw;
        }
    }
}