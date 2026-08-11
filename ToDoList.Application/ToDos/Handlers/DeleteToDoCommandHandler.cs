using AutoMapper;
using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Data;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Commom.Cache;
using ToDoList.Domain.Commom.Persistence;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Application.ToDos.Handlers
{
    public class DeleteToDoCommandHandler : IRequestHandler<DeleteToDoCommand, bool>
    {
        private readonly IRepository<ToDo> _toDoRepository;
        private readonly IMapper _mapper;
        private readonly ICurrentCompany _currentCompany;
        private readonly ILogger<DeleteToDoCommandHandler> _logger;
        private readonly IDbConnectionFactory _connectionFactory;
        private const string DeleteToDoSql = @"DELETE FROM dbo.ToDo 
                                               WHERE PublicId = @PublicId 
                                               AND CompanyId = @CompanyId";
        private readonly IRedisCacheService _redisCacheService;
        public DeleteToDoCommandHandler(ILogger<DeleteToDoCommandHandler> logger, IDbConnectionFactory connectionFactory, IRedisCacheService redisCacheService, IMapper mapper, IRepository<ToDo> toDoRepository, ICurrentCompany currentCompany)
        {
            _toDoRepository = toDoRepository;
            _mapper = mapper;
            _currentCompany = currentCompany;
            _logger = logger;
            _connectionFactory = connectionFactory;
            _redisCacheService = redisCacheService;

        }
        public async Task<bool> Handle(DeleteToDoCommand request, CancellationToken cancellationToken)
        {
            //var todo = await _toDoRepository.Query().FirstOrDefaultAsync(a => a.PublicId == request.PublicId && a.IsActive == true && a.CompanyId == _currentCompany.CompanyId);
            //if (todo == null)
            //    return false;
            //await _toDoRepository.DeleteAsync(todo);

            using var connection = _connectionFactory.CreateConnection();
            connection.Open();
            using (var tran = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    var rows = await connection.ExecuteAsync(new CommandDefinition(
                    DeleteToDoSql,
                    new
                    {
                        PublicId = request.PublicId,
                        CompanyId = _currentCompany.CompanyId,
                    },
                    tran,
                    cancellationToken: cancellationToken));
                    if (rows == 0)
                        throw new Exception("Registro não encontrado.");
                    tran.Commit();
                    _logger.LogInformation("Tarefa deletada {PublicId}", request.PublicId);
                    await _redisCacheService.SetNewVersionAsync(RedisKeys.CompanyVersion(_currentCompany.CompanyId));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao deletar tarefa");

                    tran.Rollback();

                    throw;
                }
            }
            connection.Close();
            return true;
        }
    }
}
