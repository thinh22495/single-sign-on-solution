using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Repositories.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Repositories
{
    public class BaseRepository<TEntity> : IRepository<TEntity> where TEntity : class
    {
        protected DbContext DbContext { get; private set; }
        protected readonly DbSet<TEntity> _dbSet;

        public BaseRepository(DbContext dbContext)
        {
            DbContext = dbContext;
            _dbSet = DbContext.Set<TEntity>();
        }

        public async Task AddEntityAsync(TEntity entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public void AddEntity(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        public async Task DeleteEntityAsync(TEntity entity)
        {
            _dbSet.Remove(entity);
            await Task.CompletedTask;
        }

        public IQueryable<TEntity> GetQuery(Func<DbSet<TEntity>, IQueryable<TEntity>>? func = null)
        {
            return func != null ? func(_dbSet) : _dbSet;
        }

        public async Task UpdateEntityAsync(TEntity entity)
        {
            DbContext.Attach(entity);
            DbContext.Entry(entity).State = EntityState.Modified;
            await Task.CompletedTask;
        }

        public IDbContextTransaction BeginTransaction()
        {
            return DbContext.Database.BeginTransaction();
        }
    }
}
