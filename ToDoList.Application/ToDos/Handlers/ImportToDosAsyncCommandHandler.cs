
using ClosedXML.Excel;
using MediatR;
using ToDoList.Application.Commom;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Application.ToDos.Commands;
using ToDoList.Application.ToDos.Responses;
using ToDoList.Domain.Commom;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;
using ToDoList.Domain.MessageBus;
using ToDoList.Domain.Messages;

namespace ToDoList.Application.ToDos.Handlers
{
    public class ImportToDosAsyncCommandHandler : IRequestHandler<ImportToDosAsyncCommand, ImportToDosAsyncResponse>
    {
        private readonly IFileStorage _fileStorage;
        private readonly IRepository<ImportJob> _importRepository;
        private readonly IMessageBus _messageBus;
        private readonly ICurrentCompany _currentCompany;

        public ImportToDosAsyncCommandHandler(
            IFileStorage fileStorage,
            IRepository<ImportJob> importRepository,
            IMessageBus messageBus,
            ICurrentCompany currentCompany)
        {
            _fileStorage = fileStorage;
            _importRepository = importRepository;
            _messageBus = messageBus;
            _currentCompany = currentCompany;
        }

        public async Task<ImportToDosAsyncResponse> Handle(
            ImportToDosAsyncCommand request,
            CancellationToken cancellationToken)
        {
            var importId = Guid.NewGuid();

            var filePath =
                $"imports/{_currentCompany.CompanyId}/{importId}.xlsx";

            await _fileStorage.SaveAsync(
                request.File,
                filePath,
                cancellationToken);

            var import = new ImportJob
            {
                Id = importId,
                CompanyId = _currentCompany.CompanyId,
                FilePath = filePath,
                Status = ImportStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };

            await _importRepository.AddAsync(import);

            await _messageBus.Send<ImportToDosMessage>(
                new ImportToDosMessage
                {
                    Id = importId,
                    CompanyId = _currentCompany.CompanyId,
                    FilePath = filePath
                },
                RabbitMqQueues.ImportToDos,
                cancellationToken);

            return new ImportToDosAsyncResponse
            {
                ImportId = importId,
                Status = ImportStatus.Pending
            };
        }

    }
}
