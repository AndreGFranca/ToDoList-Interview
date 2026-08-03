using ToDoList.Application.Commom.Interfaces;
using ToDoList.Domain.Interfaces.Repositories;


namespace ToDoList.Infrastructure.Repositories
{
    public class Repository<TEntity> : IRepository<TEntity>
        where TEntity : class
    {
        protected readonly IApplicationDbContext Context;

        public Repository(IApplicationDbContext context)
        {
            Context = context;
        }

        public virtual async Task<TEntity> AddAsync(TEntity entity)
        {
            Context.Set<TEntity>().Add(entity);
            await Context.SaveChangesAsync();
            return entity;

        }

        public virtual async Task UpdateAsync(TEntity entity)
        {
            Context.Set<TEntity>().Update(entity);
            await Context.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(TEntity entity)
        {
            Context.Set<TEntity>().Remove(entity);
            await Context.SaveChangesAsync();
        }

        public virtual IQueryable<TEntity> Query()
        {
            return Context.Set<TEntity>();
        }
    }
}
