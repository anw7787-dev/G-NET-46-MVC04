using GymSystem.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Repostories.Interfaces
{
    public interface ISessionRepository : IGenericRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAndCategory(CancellationToken ct = default);
        Task<Session?> GeetCountofBookedSlots(int Sessionid, CancellationToken ct = default);

    }
}
