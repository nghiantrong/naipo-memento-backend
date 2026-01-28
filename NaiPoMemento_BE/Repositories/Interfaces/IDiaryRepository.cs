using Microsoft.AspNetCore.Http;
using Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IDiaryRepository : IGenericRepository<Diary>
    {
        Task<IEnumerable<Diary>> GetAllDiariesAsync(IHttpContextAccessor _httpContextAccessor);
    }
}
