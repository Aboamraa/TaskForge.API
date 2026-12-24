using System;
using System.Collections.Generic;
using System.Text;
using TaskForge.Domain.Entities.Abstracts;

namespace TaskForge.Domain.Contracts
{
    public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        // will support Specification pattern in future
        Task<TEntity> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(TKey id,CancellationToken ct = default);
        Task AddAsync(TEntity entity);
        Task UpdateAsync(TKey id, TEntity newEntity);
        Task DeleteAsync(TEntity entity);

    }
}
