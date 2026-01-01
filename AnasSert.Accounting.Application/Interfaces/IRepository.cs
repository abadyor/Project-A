using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AnasSert.Accounting.Application.Interfaces
{
    /// <summary>
    /// Generic repository interface for data access operations
    /// </summary>
    /// <typeparam name="T">Entity type</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Gets entity by id
        /// </summary>
        Task<T?> GetByIdAsync(int id);

        /// <summary>
        /// Gets all entities
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Finds entities based on predicate
        /// </summary>
        Task<IEnumerable<T>> ListAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Adds new entity
        /// </summary>
        Task AddAsync(T entity);

        /// <summary>
        /// Updates existing entity
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// Deletes entity
        /// </summary>
        void Delete(T entity);

        /// <summary>
        /// Checks if any entity matches the predicate
        /// </summary>
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Counts entities matching the predicate
        /// </summary>
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
    }
}
