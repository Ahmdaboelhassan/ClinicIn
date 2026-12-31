using System.Linq.Expressions;
using ClinicIn.Domain.IRepositories;
using ClinicIn.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ClinicIn.Infrastructure.Repositories;

public class Repository<T> : IRepository<T> where T : class
{
    private readonly DbSet<T> _set;

    public Repository(AppDbContext context) => _set = context.Set<T>();

    // FirstOrDefault instead of Find, so that the company filter always applies.
    public Task<T?> Get(int id) => _set.FirstOrDefaultAsync(x => EF.Property<int>(x, "Id") == id);

    public Task<T?> Get(Expression<Func<T, bool>> criteria, params string[] includes)
        => Include(_set.AsNoTracking(), includes).FirstOrDefaultAsync(criteria);

    public Task<List<T>> GetAll(Expression<Func<T, bool>> criteria, params string[] includes)
        => Include(_set.AsNoTracking(), includes).Where(criteria).ToListAsync();

    public Task<List<T>> GetAllWithTracking(Expression<Func<T, bool>> criteria, params string[] includes)
        => Include(_set, includes).Where(criteria).ToListAsync();

    public Task<List<O>> SelectAll<O>(Expression<Func<T, bool>> criteria, Expression<Func<T, O>> columns)
        => _set.AsNoTracking().Where(criteria).Select(columns).ToListAsync();

    public IQueryable<T> AsQueryable() => _set;
    public Task<bool> Exists(Expression<Func<T, bool>> criteria) => _set.AnyAsync(criteria);
    public Task<int> Count(Expression<Func<T, bool>> criteria) => _set.CountAsync(criteria);
    public async Task AddAsync(T element) => await _set.AddAsync(element);
    public Task AddRange(IEnumerable<T> elements) => _set.AddRangeAsync(elements);
    public void Update(T element) => _set.Update(element);
    public void Delete(T element) => _set.Remove(element);
    public void DeleteRange(IEnumerable<T> elements) => _set.RemoveRange(elements);

    private static IQueryable<T> Include(IQueryable<T> query, string[] includes)
        => includes.Aggregate(query, (current, include) => current.Include(include));
}
