using System;
using System.Collections.Generic;
using System.Text;
using TaskForge.Domain.Contracts;
using TaskForge.Domain.Entities.Abstracts;

namespace TaskForge.Infrastructure.Repositories.GenericRepository
{
    public class GenericRepository<TEntity, TKey> : IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public Task<TEntity> GetAllAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }
        public Task AddAsync(TEntity entity)
        {
            throw new NotImplementedException();
        }



        public Task UpdateAsync(TKey id, TEntity newEntity)
        {
            throw new NotImplementedException();
        }
        public Task DeleteAsync(TEntity entity)
        {
            throw new NotImplementedException();
        }
    }
}
