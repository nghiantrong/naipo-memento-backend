using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Models.Entities;
using Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Implement
{
    public class DiaryRepository : GenericRepository<Diary>, IDiaryRepository
    {
        public DiaryRepository(NpmDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Diary>> GetAllDiariesAsync(IHttpContextAccessor _httpContextAccessor)
        {
            var id = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "Id")?.Value;
            return await _context.Diaries
                                 .Where(d => d.UserId == id)
                                 .ToListAsync();
        }
    }
}
