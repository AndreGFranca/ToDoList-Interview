using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using ToDoList.Application.Commom.Interfaces;

namespace ToDoList.Infrastructure.Services
{
    public class LocalFileStorage : IFileStorage
    {
        private readonly string _rootPath;

        public LocalFileStorage(IConfiguration configuration)
        {
            _rootPath = configuration["FileStorage:RootPath"]
                ?? throw new InvalidOperationException(
                    "FileStorage:RootPath não configurado.");
        }

        public async Task<string> SaveAsync(
                IFormFile file,
            string path,
            CancellationToken cancellationToken)
        {
            var fullPath = GetFullPath(path);

            var directory = Path.GetDirectoryName(fullPath);

            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            await using var output =
                new FileStream(
                    fullPath,
                    FileMode.Create,
                    FileAccess.Write,
                    FileShare.None);

            await file.CopyToAsync(
                output,
                cancellationToken);

            return fullPath;
        }

        public Task<Stream> OpenReadAsync(
            string path,
            CancellationToken cancellationToken)
        {
            var fullPath = GetFullPath(path);

            Stream stream = new FileStream(
                fullPath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.Read);

            return Task.FromResult(stream);
        }

        public Task DeleteAsync(
            string path,
            CancellationToken cancellationToken)
        {
            var fullPath = GetFullPath(path);

            if (File.Exists(fullPath))
                File.Delete(fullPath);

            return Task.CompletedTask;
        }

        private string GetFullPath(string path)
        {
            return Path.Combine(
                _rootPath,
                path);
        }
    }
}
