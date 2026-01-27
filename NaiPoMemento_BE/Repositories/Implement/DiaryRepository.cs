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
        private readonly IHttpContextAccessor _httpContextAccessor;

        public DiaryRepository(NpmDbContext context, IHttpContextAccessor httpContextAccessor) : base(context)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IEnumerable<Diary>> GetAllDiariesAsync()
        {
            var id = _httpContextAccessor.HttpContext.User.Claims.FirstOrDefault(c => c.Type == "Id")?.Value;
            return await _context.Diaries
                                 .Where(d => d.UserId == id)
                                 .ToListAsync();
        }
    }
}
