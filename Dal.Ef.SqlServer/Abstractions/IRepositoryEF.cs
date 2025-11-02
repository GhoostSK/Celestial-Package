using System.Data;
using System.Linq.Expressions;

namespace Celestial.Dal.Ef.SqlServer.Abstractions;

/// Generic repository abstraction used across all EF-based data layers.
/// Provides async CRUD, bulk operations, and pagination utilities.
public interface IRepositoryEF<TEntity> where TEntity : class
{
    IUnitOfWorkEf UnitOfWork { get; }

    // -----------------------
    // Query Methods
    // -----------------------
    Task<IReadOnlyList<TResult>> FindAsync<TResult>(
        Expression<Func<TEntity, bool>> predicate,
        Expression<Func<TEntity, TResult>> selector,
        CancellationToken cancellationToken = default);

    ValueTask<TEntity?> FindByIdAsync(CancellationToken cancellationToken, params object[] ids);

    Task<TEntity?> FirstOrDefaultAsync(
        Expression<Func<TEntity, bool>> predicate,
        bool noTracking = true,
        CancellationToken cancellationToken = default);

    Task<List<TEntity>> FindByTracking<TResult>(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    Task<List<TResult>> FindWithPagination<TResult>(
        Expression<Func<TEntity, bool>> predicate,
        int pageIndex,
        int pageSize,
        Expression<Func<TEntity, TResult>> selector,
        Expression<Func<TEntity, object>>? orderBy = null,
        bool isDescending = false,
        CancellationToken cancellationToken = default)
        where TResult : class, new();

    // -----------------------
    // Mutation Methods
    // -----------------------
    void Update(TEntity entity);
    void UpdateRange(IEnumerable<TEntity> entities);

    Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

    Task<int> BulkRemove(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default);

    // -----------------------
    // Shadow Property Access
    // -----------------------
    T GetShadowPropertyValue<T>(TEntity entity, string propertyName) where T : IConvertible;
    object GetShadowPropertyValue(TEntity entity, string propertyName);

    // -----------------------
    // Bulk Operations
    // -----------------------
    Task BulkCopyAsync(DataTable data, string destinationTableName, CancellationToken cancellationToken);

    Task UpsertAsync(
        IEnumerable<TEntity> entities,
        List<string>? updateByProperties = null,
        CancellationToken cancellationToken = default);

    Task UpsertAsync(
        IEnumerable<TEntity> entities,
        List<string>? updateByProperties = null,
        List<string>? propertiesToExcludeOnUpdate = null,
        CancellationToken cancellationToken = default);

    Task BulkInsertAsync(
        IEnumerable<TEntity> entities,
        List<string>? updateByProperties = null,
        CancellationToken cancellationToken = default);

    Task BulkUpdateExtensions(
        IEnumerable<TEntity> entities,
        List<string>? updateByProperties = null,
        CancellationToken cancellationToken = default);

    Task BulkInsertOrUpdateOrDeleteAsync(
        IEnumerable<TEntity> entities,
        List<string>? updateByProperties = null,
        CancellationToken cancellationToken = default);

    Task BulkInsertOrUpdateOrDeleteAsync(
        IEnumerable<TEntity> entities,
        List<string>? updateByProperties = null,
        List<string>? propertiesToExcludeOnUpdate = null,
        Expression<Func<TEntity, bool>>? softDeleteExpression = null,
        CancellationToken cancellationToken = default);
}