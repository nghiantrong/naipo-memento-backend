using Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IGenericRepository<Anniversary> AnniversaryRepo { get; }
        IGenericRepository<AnniversaryUser> AnniversaryUserRepo { get; }
        IGenericRepository<Diary> DiaryRepo { get; }
        IGenericRepository<Event> EventRepo { get; }
        IGenericRepository<Note> NoteRepo { get; }
        IGenericRepository<Notification> NotificationRepo { get; }
        IGenericRepository<User> UserRepo { get; }

        Task<int> SaveChangesAsync();
    }
}
