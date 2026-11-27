using Library.MVC.Data;
using Library.MVC.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.MVC.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly LibraryDbContext _db;
    private readonly DbSet<T> _set;

    public GenericRepository(LibraryDbContext db)
    {
        _db = db;
        _set = db.Set<T>();
    }

    public IQueryable<T> Query() => _set.AsQueryable();

    public async Task<IReadOnlyList<T>> GetAllAsync() =>
        await _set.AsNoTracking().ToListAsync();

    public Task<T?> GetByIdAsync(int id) =>
        _set.FirstOrDefaultAsync(e => e.Id == id);

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);

    public Task<int> SaveChangesAsync() => _db.SaveChangesAsync();
}
