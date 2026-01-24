using Models.Entities;
using Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repositories.Implement
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly NpmDbContext _context;
        private IGenericRepository<Anniversary> _anniversaryRepo;
        private IGenericRepository<AnniversaryUser> _anniversaryUserRepo;
        private IGenericRepository<Diary> _diaryRepo;
        private IGenericRepository<Event> _eventRepo;
        private IGenericRepository<Note> _noteRepo;
        private IGenericRepository<Notification> _notificationRepo;
        private IGenericRepository<User> _userRepo;

        public UnitOfWork(NpmDbContext context)
        {
            _context = context;
        }

        public IGenericRepository<Anniversary> AnniversaryRepo => _anniversaryRepo ??= new GenericRepository<Anniversary>(_context);
        public IGenericRepository<AnniversaryUser> AnniversaryUserRepo => _anniversaryUserRepo ??= new GenericRepository<AnniversaryUser>(_context);
        public IGenericRepository<Diary> DiaryRepo => _diaryRepo ??= new GenericRepository<Diary>(_context);
        public IGenericRepository<Event> EventRepo => _eventRepo ??= new GenericRepository<Event>(_context);
        public IGenericRepository<Note> NoteRepo => _noteRepo ??= new GenericRepository<Note>(_context);
        public IGenericRepository<Notification> NotificationRepo => _notificationRepo ??= new GenericRepository<Notification>(_context);
        public IGenericRepository<User> UserRepo => _userRepo ??= new GenericRepository<User>(_context);

        public void Dispose()
        {
            _context.Dispose();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
