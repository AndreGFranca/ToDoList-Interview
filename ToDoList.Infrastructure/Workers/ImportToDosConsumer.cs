using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.Messages;

namespace ToDoList.Infrastructure.Workers
{
    public class ImportToDosConsumer
    {
        private readonly IFileStorage _fileStorage;
        private readonly IExcelReader<ToDo> _excelReader;
        private readonly IToDoBulkRepository _bulkRepository;
        private readonly IRepository<ImportJob> _importRepository;
        private readonly IExcelReaderStrategy<ToDo> _excelReaderStrategy;
        private readonly ILogger<ImportToDosConsumer> _logger;

        public ImportToDosConsumer(
            IFileStorage fileStorage,
            IExcelReader<ToDo> excelReader,
            IToDoBulkRepository bulkRepository,
            IRepository<ImportJob> importRepository,
            ILogger<ImportToDosConsumer> logger,
            IExcelReaderStrategy<ToDo> excelReaderStrategy)
        {
            _fileStorage = fileStorage;
            _excelReader = excelReader;
            _bulkRepository = bulkRepository;
            _importRepository = importRepository;
            _logger = logger;
            _excelReaderStrategy = excelReaderStrategy;
        }

        public async Task ProcessAsync(
            ImportToDosMessage message,
            CancellationToken cancellationToken)
        {
            var import = await _importRepository
                .Query()
                .FirstOrDefaultAsync(
                    x => x.Id == message.Id,
                    cancellationToken);

            if (import == null)
            {
                throw new InvalidOperationException(
                    $"Importação {message.Id} não encontrada.");
            }

            try
            {
                import.Status = ImportStatus.Processing;

                await _importRepository.UpdateAsync(
                    import);

                await using var stream =
                    await _fileStorage.OpenReadAsync(
                        message.FilePath,
                        cancellationToken);

                var todos =
                    await _excelReader.ReadAsync(
                        stream,
                        message.CompanyId,
                        _excelReaderStrategy,
                        cancellationToken);

                if (todos.Items.Count == 0)
                {
                    import.Status = ImportStatus.Completed;
                    import.Processed = 0;

                    await _importRepository.UpdateAsync(
                        import);

                    return;
                }

                await _bulkRepository.BulkInsertAsync(
                    todos.Items,
                    cancellationToken);

                import.Status = ImportStatus.Completed;
                import.Processed = todos.Items.Count;
                import.CompletedAt = DateTime.UtcNow;

                await _importRepository.UpdateAsync(
                    import);

                _logger.LogInformation(
                    "Importação {ImportId} finalizada. {Count} registros.",
                    message.Id,
                    todos.Items.Count);
            }
            catch (Exception ex)
            {
                import.Status = ImportStatus.Failed;
                import.Error = ex.Message;

                await _importRepository.UpdateAsync(
                    import);

                throw;
            }
        }
    }
}
