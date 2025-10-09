namespace Gymlio.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IMembershipRepository Memberships { get; }
    
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}