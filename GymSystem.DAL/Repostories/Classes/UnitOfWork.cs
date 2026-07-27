using GymSystem.DAL.Date.DbContexts;
using GymSystem.DAL.Date.Models;
using GymSystem.DAL.Repostories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Repostories.Classes
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly GymDbContext _dbContext;
        private readonly Dictionary<string, object> _repositories = [];

        public UnitOfWork(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new()
        {
            //check TEntity ==> type
            var typeName = typeof(TEntity).Name;

            //if exist==> return
            if (_repositories.TryGetValue(typeName, out object? value))
                return (IGenericRepository<TEntity>)value;
            //if not ==> create -store
            else
            {
                var repo = new GenreicRepository<TEntity>(_dbContext);
                _repositories[typeName] = repo;
                return repo;
            }

        }
        public async Task<int> SaveChangesAsync(CancellationToken ct = default) => await _dbContext.SaveChangesAsync(ct);
    }
}
