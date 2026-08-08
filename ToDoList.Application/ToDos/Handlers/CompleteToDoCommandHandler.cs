using AutoMapper;
using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Domain.Commom.Persistence;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Application.ToDos.Handlers
{
    public class CompleteToDoCommandHandler : IRequestHandler<CompleteToDoCommand, bool>
    {
        private readonly IRepository<ToDo> _toDoRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentCompany _currentCompany;
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<CompleteToDoCommandHandler> _logger;
        private readonly IRedisCacheService _redisCacheService;
        private const string BaseCompleteToDoSql = @"  UPDATE dbo.ToDo 
                                                       SET ModifyAt = GETDATE(),
                                                           Status = @Status
                                                       WHERE PublicId = @PublicId 
                                                       AND CompanyId = @CompanyId
                                                        ";
        public CompleteToDoCommandHandler(ILogger<CompleteToDoCommandHandler> logger, IDbConnectionFactory connectionFactory, IRedisCacheService redisCacheService, IMapper mapper, IRepository<ToDo> toDoRepository, ICurrentCompany currentCompany)
        {
            _toDoRepository = toDoRepository;
            _mapper = mapper;
            _currentCompany = currentCompany;
            _logger = logger;
            _connectionFactory = connectionFactory;
            _redisCacheService = redisCacheService;

        }

        public async Task<bool> Handle(CompleteToDoCommand request, CancellationToken cancellationToken)
        {
            var parameters = new
            {
                Status = ToDoStatus.Concluida,
                CompanyId = _currentCompany.CompanyId,
            };

            using var connection = _connectionFactory.CreateConnection();
            connection.Open();
            using (var tran = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    var rows = await connection.ExecuteAsync(new CommandDefinition(
                    BaseCompleteToDoSql,
                    parameters,
                    tran,
                    cancellationToken: cancellationToken));
                    if (rows == 0)
                        throw new Exception("Tarefa não encontrada!");
                    tran.Commit();

                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao atualizar a tarefa");

                    tran.Rollback();

                    throw;
                }
            }
            return true;
        }
    }
}
