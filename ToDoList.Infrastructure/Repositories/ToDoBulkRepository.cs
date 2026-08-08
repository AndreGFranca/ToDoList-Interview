using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.ComponentModel.DataAnnotations;
using System.Data;
using ToDoList.Domain.Commom.Enums;
using ToDoList.Domain.Entities;
using ToDoList.Domain.Interfaces.Repositories;

namespace ToDoList.Infrastructure.Repositories
{
    public class ToDoBulkRepository : IToDoBulkRepository
    {
        private readonly string _connectionString;

        public ToDoBulkRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("api-db")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' não encontrada.");
        }
        public async Task BulkInsertAsync(
            IEnumerable<ToDo> todos,
            CancellationToken cancellationToken)
        {
            await using var connection = new SqlConnection(_connectionString);

            await connection.OpenAsync(cancellationToken);

            using var bulkCopy = new SqlBulkCopy(connection)
            {
                DestinationTableName = "ToDos",
                BatchSize = 5000,
                BulkCopyTimeout = 300
            };
        //            public DateOnly DueDate { get; set; }
        //[Required]
        //public ToDoStatus Status { get; set; }
        //[Required]
        //public ToDoPriority Priority { get; set; }
        bulkCopy.ColumnMappings.Add("Title", "Title");
            bulkCopy.ColumnMappings.Add("Description", "Description");
            bulkCopy.ColumnMappings.Add("DueDate", "DueDate");
            bulkCopy.ColumnMappings.Add("PublicId", "PublicId");
            bulkCopy.ColumnMappings.Add("CompanyId", "CompanyId");
            bulkCopy.ColumnMappings.Add("Status", "Status");
            bulkCopy.ColumnMappings.Add("Priority", "Priority");
            bulkCopy.ColumnMappings.Add("CreatedAt", "CreatedAt");
            bulkCopy.ColumnMappings.Add("IsActive", "IsActive");

            var table = new DataTable();

            table.Columns.Add("Title", typeof(string));
            table.Columns.Add("Description", typeof(string));
            table.Columns.Add("DueDate", typeof(bool));
            table.Columns.Add("PublicId", typeof(Guid));
            table.Columns.Add("CompanyId", typeof(int));
            table.Columns.Add("Status", typeof(byte));
            table.Columns.Add("Priority", typeof(byte));
            table.Columns.Add("CreatedAt", typeof(DateTime));
            table.Columns.Add("IsActive", typeof(bool));

            foreach (var todo in todos)
            {
                table.Rows.Add(
                    todo.Title ?? (object)DBNull.Value,
                    todo.Description,
                    todo.DueDate,
                    todo.PublicId,
                    todo.CompanyId,
                    todo.Status,
                    todo.Priority,
                    todo.CreatedAt,
                    todo.IsActive);
            }

            await bulkCopy.WriteToServerAsync(
                table,
                cancellationToken);
        }
    }
}
