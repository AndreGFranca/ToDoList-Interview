using AutoMapper;
using Dapper;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Data;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.ToDos.Query;
using ToDoList.Application.ToDos.Responses;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Commom.Cache;
using ToDoList.Domain.Commom.Persistence;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Application.ToDos.Handlers
{
    public class GetToDoByIdQueryHandler : IRequestHandler<GetToDoByIdQuery, ToDoResponse>
    {
        private readonly IMapper _mapper;
        private readonly ICurrentCompany _currentCompany;
        private readonly ILogger<GetToDoByIdQueryHandler> _logger;
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly IRedisCacheService _redisCacheService;
        private readonly TimeSpan ttl = new TimeSpan(hours: 0, minutes: 10,seconds: 0);
        private const string GetByIdToDoSql = @"SELECT 
                                                    ID,
                                                    Title,
                                                    Description,
                                                    PublicId,
                                                    DueDate,
                                                    Status,
                                                    Priority,
                                                    CompanyId,
                                                    CreatedAt,
                                                    ModifyAt,
                                                    IsActive
                                                FROM dbo.ToDo 
                                                WHERE PublicId = @PublicId AND CompanyId = @CompanyId";
        public GetToDoByIdQueryHandler(ILogger<GetToDoByIdQueryHandler> logger, IDbConnectionFactory connectionFactory, IRedisCacheService redisCacheService, IMapper mapper, ICurrentCompany currentCompany)
        {
            _mapper = mapper;
            _currentCompany = currentCompany;
            _logger = logger;
            _connectionFactory = connectionFactory;
            _redisCacheService = redisCacheService;

        }
        public async Task<ToDoResponse> Handle(GetToDoByIdQuery request, CancellationToken cancellationToken)
        {
            var version = await _redisCacheService.GetAsync<long>(RedisKeys.CompanyVersion(_currentCompany.CompanyId));
            var cache = await _redisCacheService.GetAsync<ToDoResponse>(RedisKeys.Todo(_currentCompany.CompanyId, request.PublicId, version));
            if (cache != null)
            {
                _logger.LogInformation("consulta da Tarefa {PublicId}", cache.Id);
                return cache;
            }
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();
            try
            {
                var toDo = await connection.QuerySingleOrDefaultAsync<ToDo>(new CommandDefinition(
                GetByIdToDoSql,
                new
                {
                    PublicId = request.PublicId,
                    CompanyId = _currentCompany.CompanyId,
                },
                cancellationToken: cancellationToken));

                connection.Close();
                if (toDo == null)
                    throw new Exception("Registro não encontrado.");
                var result = _mapper.Map<ToDoResponse>(toDo);
                await _redisCacheService.SetAsync<ToDoResponse>(RedisKeys.Todo(_currentCompany.CompanyId, request.PublicId, version), result, expiration: ttl);
                _logger.LogInformation("consulta da Tarefa {PublicId}", result.Id);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao consultar tarefa");

                throw;
            }
            
        }
    }
}
