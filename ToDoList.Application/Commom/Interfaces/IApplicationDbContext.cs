using Microsoft.EntityFrameworkCore;
using ToDoList.Domain.Entities;

namespace ToDoList.Application.Commom.Interfaces
{
    public interface IApplicationDbContext
    {

        DbSet<Company> Companies { get; set; }
        DbSet<ToDo> ToDos { get; set; }
        DbSet<ApiKey> ApiKeys { get; set; }
        DbSet<ImportJob> ImportJobs { get; set; }
        DbSet<TEntity> Set<TEntity>() where TEntity : class;

        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}
