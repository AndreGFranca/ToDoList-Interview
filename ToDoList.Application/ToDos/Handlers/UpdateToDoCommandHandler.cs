using AutoMapper;
using Dapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Text;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Application.ToDos.DTOs;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Domain.Commom.Persistence;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Application.ToDos.Handlers
{
    public class UpdateToDoCommandHandler : IRequestHandler<UpdateToDoCommand, bool>
    {
        private readonly IMapper _mapper;
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly ILogger<UpdateToDoCommandHandler> _logger;
        private readonly ICurrentCompany _currentCompany;
        private readonly IRedisCacheService _redisCacheService;
        private const string BaseUpdateToDoSql = @"UPDATE dbo.ToDo 
                                               SET ModifyAt = GETDATE()";
        public UpdateToDoCommandHandler(ILogger<UpdateToDoCommandHandler> logger, IDbConnectionFactory connectionFactory, IRedisCacheService redisCacheService, IMapper mapper, ICurrentCompany currentCompany)
        {
            _mapper = mapper;
            _connectionFactory = connectionFactory;
            _logger = logger;
            _currentCompany = currentCompany;
            _redisCacheService = redisCacheService;

        }
        public async Task<bool> Handle(UpdateToDoCommand request, CancellationToken cancellationToken)
        {
            //var entity = await _toDoRepository.Query().FirstOrDefaultAsync(a => a.PublicId == request.PublicId);

            var sql = new StringBuilder(BaseUpdateToDoSql);

            if (!string.IsNullOrWhiteSpace(request.Title))
                sql.Append(",Title = @Title");

            if (!string.IsNullOrWhiteSpace(request.Description))
                sql.Append(",Description = @Description");

            if (request.Status.HasValue)
                sql.Append(",Status = @Status");

            if (request.Priority.HasValue)
                sql.Append(",Priority = @Priority");

            if (request.DueDate.HasValue)
                sql.Append(",DueDate = @DueDate");

            sql.Append(@"
                WHERE PublicId = @PublicId 
                AND CompanyId = @CompanyId
            ");


            var parameters = new
            {
                Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title,
                Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description,
                Status = request.Status,
                Priority = request.Priority,
                PublicId = request.PublicId,
                DueDate = request.DueDate,
                CompanyId = _currentCompany.CompanyId,
            };

            using var connection = _connectionFactory.CreateConnection();
            connection.Open();
            using (var tran = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    var rows = await connection.ExecuteAsync(new CommandDefinition(
                    sql.ToString(),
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
