namespace ToDoList.Domain.Commom.Cache
{
    public class RedisKeys
    {
        public static string TodoList(int company, string hashQuery, long version)
            => $"{version}:company:{company}:todos:{hashQuery}";

        public static string Todo(int company, Guid publicId, long version)
            => $"{version}:todo:{company}:{publicId}";

        public static string CompanyVersion(int company)
            => $"version:{company}";

    }
}
