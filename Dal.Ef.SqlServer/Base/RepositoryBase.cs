using System.Data;
using System.Linq.Expressions;
using Celestial.Dal.Ef.SqlServer.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Celestial.Dal.Ef.SqlServer.Base;

// Base repository implementing IRepositoryEf with full EF Core support.
// Supports basic CRUD, pagination, shadow properties, and simplified bulk operations.
public abstract class RepositoryBase<TEntity> : IRepositoryEF<TEntity> where TEntity : class
{
    protected readonly DbContext _context;
    protected readonly DbSet<TEntity> _dbSet;

    protected RepositoryBase(DbContext context)
    {
        _context = context;
        _dbSet = _context.Set<TEntity>();
    }

    protected IQueryable<TEntity> Table => _dbSet;
    protected IQueryable<TEntity> TableNoTracking => _dbSet.AsNoTracking();

    public IUnitOfWorkEf UnitOfWork => _context as IUnitOfWorkEf
                                       ?? throw new InvalidOperationException(
                                           "DbContext does not implement IUnitOfWorkEf.");

    // --------------------------------------------------------
    // Query Operations
    // --------------------------------------------------------

    public async ValueTask<TEntity?> FindByIdAsync(CancellationToken cancellationToken, params object[] ids)
    {
        return await _dbSet.FindAsync(ids, cancellationToken);
    }

    public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate,
        bool noTracking = true, CancellationToken cancellationToken = default)
    {
        var query = noTracking ? _dbSet.AsNoTracking() : _dbSet;
        return await query.FirstOrDefaultAsync(predicate, cancellationToken);
    }

    public async Task<IReadOnlyList<TResult>> FindAsync<TResult>(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<TEntity, TResult>> selector,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking()
            .Where(predicate)
            .Select(selector)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<TEntity>> FindByTracking<TResult>(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.Where(predicate).ToListAsync(cancellationToken);
    }

    public async Task<List<TResult>> FindWithPagination<TResult>(
        Expression<Func<TEntity, bool>> predicate,
        int pageIndex,
        int pageSize,
        Expression<Func<TEntity, TResult>> selector,
        Expression<Func<TEntity, object>>? orderBy = null,
        bool isDescending = false,
        CancellationToken cancellationToken = default)
        where TResult : class, new()
    {
        IQueryable<TEntity> query = _dbSet.Where(predicate);
        if (orderBy != null)
            query = isDescending ? query.OrderByDescending(orderBy) : query.OrderBy(orderBy);

        return await query
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(selector)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    // --------------------------------------------------------
    // Mutation Operations
    // --------------------------------------------------------

    public async Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddAsync(entity, cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(entities, cancellationToken);
    }

    public void Update(TEntity entity)
    {
        _dbSet.Update(entity);
    }

    public void UpdateRange(IEnumerable<TEntity> entities)
    {
        _dbSet.UpdateRange(entities);
    }

    public async Task<int> BulkRemove(Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var entities = await _dbSet.Where(predicate).ToListAsync(cancellationToken);
        _dbSet.RemoveRange(entities);
        return await _context.SaveChangesAsync(cancellationToken);
    }

    // --------------------------------------------------------
    // Shadow Properties
    // --------------------------------------------------------

    public T GetShadowPropertyValue<T>(TEntity entity, string propertyName) where T : IConvertible
    {
        var entry = _context.Entry(entity);
        return (T)Convert.ChangeType(entry.Property(propertyName).CurrentValue, typeof(T));
    }

    public object GetShadowPropertyValue(TEntity entity, string propertyName)
    {
        var entry = _context.Entry(entity);
        return entry.Property(propertyName).CurrentValue!;
    }

    // --------------------------------------------------------
    // Simplified Bulk Operations
    // --------------------------------------------------------

    public async Task BulkCopyAsync(DataTable data, string destinationTableName, CancellationToken cancellationToken)
    {
        // No direct ADO.NET dependency here — simplified form for EF
        // (In real-world scenarios use SqlBulkCopy or EFCore.BulkExtensions)
        if (data == null || data.Rows.Count == 0)
            return;

        foreach (DataRow row in data.Rows)
        {
            var entity = Activator.CreateInstance<TEntity>()!;
            foreach (DataColumn col in data.Columns)
            {
                var prop = typeof(TEntity).GetProperty(col.ColumnName);
                if (prop != null && row[col] != DBNull.Value)
                    prop.SetValue(entity, row[col]);
            }

            await _dbSet.AddAsync(entity, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpsertAsync(IEnumerable<TEntity> entityList, List<string>? updateByProperties = null,
        CancellationToken cancellationToken = default)
    {
        foreach (var entity in entityList)
        {
            var key = _context.Entry(entity).Metadata.FindPrimaryKey();
            var keyValues = key?.Properties.Select(p => p.PropertyInfo?.GetValue(entity)).ToArray();

            var existing = keyValues != null ? await _dbSet.FindAsync(keyValues, cancellationToken) : null;
            if (existing == null)
                await _dbSet.AddAsync(entity, cancellationToken);
            else
                _context.Entry(existing).CurrentValues.SetValues(entity);
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task UpsertAsync(IEnumerable<TEntity> entityList, List<string>? updateByProperties = null,
        List<string>? propertiesToExcludeOnUpdate = null,
        CancellationToken cancellationToken = default)
    {
        foreach (var entity in entityList)
        {
            var key = _context.Entry(entity).Metadata.FindPrimaryKey();
            var keyValues = key?.Properties.Select(p => p.PropertyInfo?.GetValue(entity)).ToArray();
            var existing = keyValues != null ? await _dbSet.FindAsync(keyValues, cancellationToken) : null;

            if (existing == null)
            {
                await _dbSet.AddAsync(entity, cancellationToken);
            }
            else
            {
                var entry = _context.Entry(existing);
                foreach (var prop in typeof(TEntity).GetProperties())
                {
                    if (propertiesToExcludeOnUpdate != null &&
                        propertiesToExcludeOnUpdate.Contains(prop.Name))
                        continue;

                    var value = prop.GetValue(entity);
                    entry.Property(prop.Name).CurrentValue = value;
                }
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BulkInsertAsync(IEnumerable<TEntity> entityList, List<string>? updateByProperties = null,
        CancellationToken cancellationToken = default)
    {
        await _dbSet.AddRangeAsync(entityList, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BulkUpdateExtensions(IEnumerable<TEntity> entityList, List<string>? updateByProperties = null,
        CancellationToken cancellationToken = default)
    {
        foreach (var entity in entityList)
            _dbSet.Update(entity);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BulkInsertOrUpdateOrDeleteAsync(IEnumerable<TEntity> entityList,
        List<string>? updateByProperties = null, CancellationToken cancellationToken = default)
    {
        // For now, Upsert = Insert or Update (no delete)
        await UpsertAsync(entityList, updateByProperties, cancellationToken);
    }

    public async Task BulkInsertOrUpdateOrDeleteAsync(
        IEnumerable<TEntity> entityList,
        List<string>? updateByProperties = null,
        List<string>? propertiesToExcludeOnUpdate = null,
        Expression<Func<TEntity, bool>>? softDeleteExpression = null,
        CancellationToken cancellationToken = default)
    {
        await UpsertAsync(entityList, updateByProperties, propertiesToExcludeOnUpdate, cancellationToken);

        if (softDeleteExpression != null)
        {
            var toDelete = await _dbSet.Where(softDeleteExpression).ToListAsync(cancellationToken);
            if (toDelete.Any())
            {
                _dbSet.RemoveRange(toDelete);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }
    }

    public async Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        return await _dbSet.AsNoTracking()
            .Where(predicate)
            .ToListAsync(cancellationToken);
    }
}