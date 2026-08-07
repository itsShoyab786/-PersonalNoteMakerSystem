using Notes.Core.Entities;

namespace Notes.Core.Interfaces.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<UserNote?>> GetByUserIdAsync(int userId);
        Task<T?> GetByEmailAsync(string email);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
