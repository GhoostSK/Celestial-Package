namespace Celestial.Dal.Ef.SqlServer.Abstractions;

public interface IUnitOfWorkEf : IDisposable
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    int SaveChanges();

    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
    Task<Guid> ExecuteTransactionalAsync(Func<Task> action);
}