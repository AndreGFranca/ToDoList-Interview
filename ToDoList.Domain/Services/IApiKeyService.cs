
namespace ToDoList.Domain.Services
{
    public interface IApiKeyService
    {
        string Generate();
        string Hash(string apiKey);
    }
}
