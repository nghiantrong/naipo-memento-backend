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
    public class EventRepository : GenericRepository<Event>, IEventRepository
    {
        public EventRepository(NpmDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Event>> GetEventsByUserIdAsync(string userId)
        {
            return await _context.Events
                                 .Where(e => e.UserId == userId)
                                 .ToListAsync();
        }
    }
}
