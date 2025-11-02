namespace Celestial.Dal.Ef.SqlServer.Abstractions;

public abstract class DbBaseEntity<TKey>
{
    public TKey Id { get; set; } = default!;
}