using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoList.Application.Commom.Interfaces
{
    public interface IFileStorage
    {
        Task<string> SaveAsync(
            IFormFile file,
            string path,
            CancellationToken cancellationToken
        );

        Task<Stream> OpenReadAsync(
            string path,
            CancellationToken cancellationToken
        );

        Task DeleteAsync(
            string path,
            CancellationToken cancellationToken
        );
    }
}
