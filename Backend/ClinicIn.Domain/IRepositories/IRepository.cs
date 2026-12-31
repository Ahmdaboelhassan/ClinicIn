using System.Linq.Expressions;

namespace ClinicIn.Domain.IRepositories;

public interface IRepository<T> where T : class
{
    Task<T?> Get(int id);
    Task<T?> Get(Expression<Func<T, bool>> criteria, params string[] includes);
    Task<List<T>> GetAll(Expression<Func<T, bool>> criteria, params string[] includes);
    Task<List<T>> GetAllWithTracking(Expression<Func<T, bool>> criteria, params string[] includes);
    Task<List<O>> SelectAll<O>(Expression<Func<T, bool>> criteria, Expression<Func<T, O>> columns);
    IQueryable<T> AsQueryable();
    Task<bool> Exists(Expression<Func<T, bool>> criteria);
    Task<int> Count(Expression<Func<T, bool>> criteria);
    Task AddAsync(T element);
    Task AddRange(IEnumerable<T> elements);
    void Update(T element);
    void Delete(T element);
    void DeleteRange(IEnumerable<T> elements);
}
