using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Features.Definition.Repository
{

    public interface IGenericRepository<TEntity>
        where TEntity : class
    {
        // Get
        Task<TEntity?> GetByIdAsync(
            Guid id,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<TEntity>> GetAllAsync(
            CancellationToken cancellationToken = default);

        // Add
        Task AddAsync(
            TEntity entity,
            CancellationToken cancellationToken = default);

        Task AddRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default);

        // Update
        void Update(TEntity entity);

        void UpdateRange(IEnumerable<TEntity> entities);

        // Delete
        void Delete(TEntity entity);

        void DeleteRange(IEnumerable<TEntity> entities);

        // Exists
        Task<bool> ExistsAsync(
            Guid id,
            CancellationToken cancellationToken = default);
    }

}
