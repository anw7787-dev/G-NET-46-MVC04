using GymSystem.BLL.ViewModels.SessionsViewModel;
using GymSystem.BLL.ViewModels.SessionViewModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.BLL.Service.InterFaces
{
    public interface ISessionService
    { 
        Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync(CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model,CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<categorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default);
    }
}
