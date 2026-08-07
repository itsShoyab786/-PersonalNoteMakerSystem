using Notes.Core.Entities;
using Notes.Core.Interfaces.Repository;
using Notes.Infrastructure.Data;

namespace Notes.Infrastructure.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IRepository<User> Users { get; }
        public IRepository<UserNote> Notes { get; }
        public IRepository<UserOtp> UserOtps { get; }

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Users = new GenericRepository<User>(_context);
            Notes = new GenericRepository<UserNote>(_context);
            UserOtps = new GenericRepository<UserOtp>(_context);

        }

        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
