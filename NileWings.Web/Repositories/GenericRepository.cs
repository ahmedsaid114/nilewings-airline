using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using NileWings.Web.Data;

namespace NileWings.Web.Repositories;

/// <summary>
/// One implementation of IGenericRepository that works for every entity in the DbContext.
/// </summary>
public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    private readonly AppDbContext _context;
    private readonly DbSet<T> _set;

    public GenericRepository(AppDbContext context)
    {
        _context = context;
        _set = context.Set<T>();
    }

    public Task<T?> GetByIdAsync(params object[] keyValues)
        => _set.FindAsync(keyValues).AsTask();

    public async Task<IReadOnlyList<T>> GetAllAsync()
        => await _set.AsNoTracking().ToListAsync();

    public async Task<IReadOnlyList<T>> FindAsync(Expression<Func<T, bool>> predicate)
        => await _set.AsNoTracking().Where(predicate).ToListAsync();

    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        => _set.FirstOrDefaultAsync(predicate);

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        => _set.AnyAsync(predicate);

    public Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null)
        => predicate is null ? _set.CountAsync() : _set.CountAsync(predicate);

    public async Task AddAsync(T entity) => await _set.AddAsync(entity);

    public async Task AddRangeAsync(IEnumerable<T> entities) => await _set.AddRangeAsync(entities);

    public void Update(T entity) => _set.Update(entity);

    public void Remove(T entity) => _set.Remove(entity);

    public void RemoveRange(IEnumerable<T> entities) => _set.RemoveRange(entities);

    public IQueryable<T> Query() => _set.AsQueryable();

    public Task<int> SaveChangesAsync() => _context.SaveChangesAsync();
}
