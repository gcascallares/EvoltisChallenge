using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Evoltis.Application.Repositories.Interfaces
{
    public interface IGenericRepository<TEntity> where TEntity : class
    {
        Task ReloadEntityAsync(TEntity entity);

        #region Métodos asincrónicos
        Task<TEntity> GetByIdAsync(int id);

        Task<IEnumerable<TEntity>> GetAllAsync();

        Task<TEntity> GetByIdAsync(int id, params Expression<Func<TEntity, object>>[] includes);
        Task<IEnumerable<TEntity>> GetAllAsync(params Expression<Func<TEntity, object>>[] includes);

        Task AddAsync(TEntity entity);
        #endregion

        #region Métodos sincrónicos

        void Update(TEntity entity);
        void Remove(TEntity entity);
        #endregion
    }
}
