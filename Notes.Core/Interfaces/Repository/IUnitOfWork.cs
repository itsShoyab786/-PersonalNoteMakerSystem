using Notes.Core.Entities;

namespace Notes.Core.Interfaces.Repository
{
    public interface IUnitOfWork
    {
        IRepository<User> Users { get; }
        IRepository<UserNote> Notes { get; }
        IRepository<UserOtp> UserOtps { get; }
        Task<int> SaveAsync();
    }
}
