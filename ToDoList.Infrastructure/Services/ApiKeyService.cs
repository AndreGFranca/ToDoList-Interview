using System.Security.Cryptography;
using System.Text;
using ToDoList.Domain.Services;

namespace ToDoList.Infrastructure.Services
{
    public class ApiKeyService : IApiKeyService
    {
        public string Generate()
        {
            var bytes = RandomNumberGenerator.GetBytes(32);

            return $"sk_{Convert.ToBase64String(bytes).Replace("+", "-").Replace("/", "_").Replace("=", "")}";
        }

        public string Hash(string apiKey)
        {
            var hash = SHA256.HashData(
                Encoding.UTF8.GetBytes(apiKey));

            return Convert.ToHexString(hash);
        }
    }
}
