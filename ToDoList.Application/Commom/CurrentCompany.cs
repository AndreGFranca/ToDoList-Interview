using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoList.Domain.Commom;

namespace ToDoList.Application.Commom
{
    public class CurrentCompany
         : ICurrentCompany
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentCompany(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public int CompanyId
        {
            get
            {
                var value = _httpContextAccessor.HttpContext?
                    .User
                    .FindFirst("CompanyId")?
                    .Value;

                if (string.IsNullOrEmpty(value))
                    throw new UnauthorizedAccessException();

                return int.Parse(value);
            }
        }

    }
}
