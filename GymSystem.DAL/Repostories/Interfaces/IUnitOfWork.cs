using GymSystem.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Repostories.Interfaces
{
    public class IUnitOfWork
    {
        IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity, new();
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        public ISessionRepository SessionRepository { get; }
          
    }
}
