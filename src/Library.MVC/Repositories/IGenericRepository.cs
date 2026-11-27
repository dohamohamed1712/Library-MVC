using Library.MVC.Models.Entities;

namespace Library.MVC.Repositories;

public interface IGenericRepository<T> where T : BaseEntity
{
    IQueryable<T> Query();

    Task<IReadOnlyList<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);

    Task AddAsync(T entity);

    void Update(T entity);

    void Remove(T entity);

    Task<int> SaveChangesAsync();
}
