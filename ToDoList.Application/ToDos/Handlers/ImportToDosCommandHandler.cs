using Dapper;
using MediatR;
using Microsoft.Extensions.Logging;
using System.Data;
using ToDoList.Application.Commom;
using ToDoList.Application.Commom.Excel;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Application.ToDos.Responses;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Commom.Cache;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Domain.Commom.Persistence;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.MessageBus;
using ToDoList.Domain.Messages;

namespace ToDoList.Application.ToDos.Handlers
{
    internal class ImportToDosCommandHandler : IRequestHandler<ImportToDosCommand, ExcelImportResult<ToDo>>
    {
        private readonly IFileStorage _fileStorage;
        private readonly ICurrentCompany _currentCompany;
        private readonly ILogger<ImportToDosCommandHandler> _logger;
        private readonly IDbConnectionFactory _connectionFactory;
        private readonly IExcelReader<ToDo> _excelReader;
        private readonly IExcelReaderStrategy<ToDo> _excelReaderStrategy;
        private readonly IRedisCacheService _redisCacheService;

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
        public ImportToDosCommandHandler(
            ILogger<ImportToDosCommandHandler> logger,
            IDbConnectionFactory connectionFactory,
            IRedisCacheService redisCacheService,
            IFileStorage fileStorage,
            ICurrentCompany currentCompany,
            IExcelReader<ToDo> excelReader,
            IExcelReaderStrategy<ToDo> excelReaderStrategy)
        {
            _logger = logger;
            _connectionFactory = connectionFactory;
            _fileStorage = fileStorage;
            _currentCompany = currentCompany;
            _excelReader = excelReader;
            _excelReaderStrategy = excelReaderStrategy;
            _redisCacheService = redisCacheService;
        }

        public async Task<ExcelImportResult<ToDo>> Handle(
            ImportToDosCommand request,
            CancellationToken cancellationToken)
        {
            var importId = Guid.NewGuid();

            var filePath =
                $"imports/{_currentCompany.CompanyId}/{importId}.xlsx";

           var pathSaved = await _fileStorage.SaveAsync(
                request.File,
                filePath,
                cancellationToken);
            Stream stream = new FileStream(
                                    pathSaved,
                                    FileMode.Open,
                                    FileAccess.Read,
                                    FileShare.Read);
            var result = await _excelReader.ReadAsync(stream, _currentCompany.CompanyId, _excelReaderStrategy, cancellationToken);

            using var connection = _connectionFactory.CreateConnection();
            connection.Open();
            using (var tran = connection.BeginTransaction(IsolationLevel.ReadCommitted))
            {
                try
                {
                    foreach (var toDo in result.Items)
                    {
                        var rows = await connection.ExecuteAsync(new CommandDefinition(
                        InsertToDoSql,
                        new
                        {
                            Title = toDo.Title,
                            Description = toDo.Description,
                            PublicId = Guid.NewGuid(),
                            DueDate = toDo.DueDate,
                            Status = toDo.Status,
                            Priority = toDo.Priority,
                            CompanyId = _currentCompany.CompanyId,
                            IsActive = 1,
                            CreatedAt = DateTime.UtcNow,
                        },
                        tran,
                        cancellationToken: cancellationToken));
                        if (rows == 0)
                            throw new Exception("Registro não inserido.");
                    }
                    tran.Commit();
                    await _redisCacheService.SetNewVersionAsync(RedisKeys.CompanyVersion(_currentCompany.CompanyId));
                    _logger.LogInformation("importação das Tarefas da empresa {CompanyId} concluidas!", _currentCompany.CompanyId);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao criar ToDo");

                    tran.Rollback();

                    throw;
                }
            }
            connection.Close();
            return result;
        }

    }
}
