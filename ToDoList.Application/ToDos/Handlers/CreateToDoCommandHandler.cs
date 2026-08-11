using AutoMapper;
using Dapper;
using MediatR;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;
using System.Data;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Commom.Cache;
using ToDoList.Domain.Commom.Persistence;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.ToDos.Handlers
{
    public class CreateToDoCommandHandler : IRequestHandler<CreateToDoCommand, Guid>
    {
        private readonly IMapper _mapper;
        private readonly ICurrentCompany _currentCompany;
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<CreateToDoCommandHandler> _logger;
        private IRedisCacheService _redisCacheService;    
        private const string InsertToDoSql = @"INSERT INTO dbo.ToDo(
                                            Title,
                                            Description,  
                                            PublicId,
                                            DueDate,
                                            Status,
                                            Priority,
                                            CompanyId,
                                            IsActive,
                                            CreatedAt)
                                        VALUES(
                                            @Title,
                                            @Description,  
                                            @PublicId,
                                            @DueDate,
                                            @Status,
                                            @Priority,
                                            @CompanyId,
                                            @IsActive,
                                            @CreatedAt
                                        )";

        public CreateToDoCommandHandler(ILogger<CreateToDoCommandHandler> logger, IDbConnectionFactory connectionFactory, IRedisCacheService redisCacheService, IMapper mapper, ICurrentCompany currentCompany)
        {
            //_toDoRepository = toDoRepository;
            _logger = logger;
            _connectionFactory = connectionFactory;
            _mapper = mapper;
            _currentCompany = currentCompany;
            _redisCacheService = redisCacheService;

        }
        public async Task<Guid> Handle(CreateToDoCommand request, CancellationToken cancellationToken)
        {
            if (request?.DueDate.Date <= DateTime.Now)
            {
                _logger.LogError("Tarefa já vencida.");
                throw new Exception("Tarefa já vencida.");
            }
            var newPublicId = Guid.NewGuid();
            using var connection = _connectionFactory.CreateConnection();
            connection.Open();

            var parameters = new
            {
                Title = request.Title,
                Description = request.Description,
                PublicId = newPublicId,
                DueDate = request.DueDate,
                Status = request.Status,
                Priority = request.Priority,
                CompanyId = _currentCompany.CompanyId,
                IsActive = 1,
                CreatedAt = DateTime.UtcNow,
            };

            using (var tran = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    var rows = await connection.ExecuteAsync(new CommandDefinition(
                    InsertToDoSql,
                    parameters,
                    tran,
                    cancellationToken: cancellationToken ));
                    if (rows == 0)
                        throw new Exception("Registro não inserido.");
                    tran.Commit();
                    await _redisCacheService.SetNewVersionAsync(RedisKeys.CompanyVersion(_currentCompany.CompanyId));
                }
                catch(Exception ex) {
                    _logger.LogError(ex, "Erro ao atualizar a tarefa");

                    tran.Rollback();

                    throw;
                }
            }
            //var toDo = await _toDoRepository.AddAsync(entity);
            connection.Close();
            _logger.LogInformation("Nova Tarefa Criada {newPublicId}", newPublicId);
            return newPublicId;
        }
    }
}
