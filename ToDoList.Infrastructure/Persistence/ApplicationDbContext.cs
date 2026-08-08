using Microsoft.EntityFrameworkCore;
using ToDoList.Application.Commom.Interfaces;
using ToDoList.Domain.Entities;
using ToDoList.Infrastructure.Casts;

namespace ToDoList.Infrastructure.Persistence
{
    public class ApplicationDbContext : DbContext, IApplicationDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Company> Companies { get; set; }
        public DbSet<ToDo> ToDos { get; set; }
        public DbSet<ApiKey> ApiKeys { get; set; }
        public DbSet<ImportJob> ImportJobs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //modelBuilder.Entity<ToDo>()
            //    .HasIndex(x => x.PublicId)
            //    .IsUnique();

            modelBuilder.Entity<Company>()
                .HasMany(x => x.ApiKeys)
                .WithOne(x => x.Company)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Company>()
                .HasMany(x => x.ToDos)
                .WithOne(x => x.Company)
                .HasForeignKey(x => x.CompanyId)
                .OnDelete(DeleteBehavior.Cascade);

            //modelBuilder.Entity<ToDo>(entity =>
            //{
            //    entity.Property(e => e.DueDate)
            //        .HasConversion(new DateOnlyConverter());
            //});
            //modelBuilder.Entity<ApiKey>()
            //    .HasIndex(x => x.KeyHash)
            //    .IsUnique();

        }
    }
}
