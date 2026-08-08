
using StackExchange.Redis;

namespace ToDoList.Application.Commom.Interfaces
{
    public interface IRedisCacheService
    {
        Task SetAsync<T>(
            string key,
            T value,
            Expiration expiration
        );

        Task<T?> GetAsync<T>(string key);

        Task RemoveAsync(string key);
        Task SetNewVersionAsync(string key);
    }
}
