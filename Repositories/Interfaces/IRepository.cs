using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Repositories.Interfaces
{
    public interface IRepository<TEntity> where TEntity : class
    {

        IQueryable<TEntity> GetQuery(Func<DbSet<TEntity>, IQueryable<TEntity>>? func = null);

        Task AddEntityAsync(TEntity entity);

        void AddEntity(TEntity entity);

        Task UpdateEntityAsync(TEntity entity);

        Task DeleteEntityAsync(TEntity entity);

        IDbContextTransaction BeginTransaction();
    }
}
