using Models.Entities;
using Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Implement
{
    public class NoteRepository : GenericRepository<Note>, INoteRepository
    {
        public NoteRepository(NpmDbContext context) : base(context)
        {
        }
    }
}
