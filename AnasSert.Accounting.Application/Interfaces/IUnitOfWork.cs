using System;
using System.Threading;
using System.Threading.Tasks;

namespace AnasSert.Accounting.Application.Interfaces
{
    /// <summary>
    /// Unit of Work pattern for managing database transactions
    /// Ensures data consistency by grouping multiple operations into a single transaction
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Gets repository for specified entity type
        /// </summary>
        IRepository<T> Repository<T>() where T : class;

        /// <summary>
        /// Saves all changes made in this unit of work to the database within a transaction
        /// </summary>
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Begins a new database transaction
        /// </summary>
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Commits the current transaction
        /// </summary>
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Rolls back the current transaction
        /// </summary>
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Executes an action within a transaction. If the action throws an exception, the transaction is rolled back.
        /// </summary>
        Task ExecuteInTransactionAsync(Func<Task> action, CancellationToken cancellationToken = default);

        /// <summary>
        /// Executes a function within a transaction. If the function throws an exception, the transaction is rolled back.
        /// </summary>
        Task<T> ExecuteInTransactionAsync<T>(Func<Task<T>> func, CancellationToken cancellationToken = default);
    }
}


