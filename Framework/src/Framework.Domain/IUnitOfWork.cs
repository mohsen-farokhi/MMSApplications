namespace Framework.Domain;
public interface IUnitOfWork : IDisposable
{
    Task<int> SaveChangesAsync
        (CancellationToken cancellationToken = default);

    Task<bool> CommitAsync
        (CancellationToken cancellationToken = default);
}
