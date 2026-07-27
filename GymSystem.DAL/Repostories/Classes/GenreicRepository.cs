using GymSystem.DAL.Date.DbContexts;
using GymSystem.DAL.Date.Models;
using GymSystem.DAL.Repostories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymSystem.DAL.Repostories.Classes
{
    public class GenreicRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDbContext _dbContext;
        private readonly DbSet<TEntity> _dbSet;

        public GenreicRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<TEntity>();
        }
        public void AddAsync(TEntity entity)
        {
            _dbSet.Add(entity);
           
        }

        public Task<bool> AnyAsync(Expression<Func<TEntity, bool>> perdicit, CancellationToken ct = default)
        {
            return _dbSet .AsNoTracking().AnyAsync(perdicit, ct); 
        }

        public void DeleteAsync(TEntity entity)
        {
            _dbSet.Remove(entity);  
            

        }

        public Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> Predicit, bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _dbSet : _dbSet.AsNoTracking();
            return query.FirstOrDefaultAsync(Predicit, ct);

        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(bool tracking = false, CancellationToken ct = default)
        {
            IQueryable<TEntity> query = tracking ? _dbSet : _dbSet.AsNoTracking();
            return await query.ToListAsync(ct);
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbSet.FindAsync(id, ct);
        }

        public void UpdateAsync(TEntity entity)
        {
            _dbSet.Update(entity);
        }
    }
}
