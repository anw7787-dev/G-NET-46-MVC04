using GymSystem.BLL.ViewModels.MemberViewModels;
using GymSystem.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.BLL.Service.InterFaces
{
    public interface IMemeberService
    {
        Task<IEnumerable<MemberViewModels>> GetAllMembersAsync(CancellationToken ct=default);
        Task <bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct=default);
        Task <MemberViewModels?> GetMemberDetailsById (int id, CancellationToken ct=default);
        Task<HealthRecordViewModel?> GetMemberHealthRecordById(int Memberid, CancellationToken ct = default);
        Task<string?> GetHealthRecordDetails(int id, CancellationToken ct);
        Task<MemberToUpdateViewModel?> GetMemberToUpdate(int Memberid, CancellationToken ct=default);

        Task <bool> UpdateMemberData (MemberToUpdateViewModel model, CancellationToken cancellationToken = default);
        Task<bool> UpdateMemberDetails(int id, MemberToUpdateViewModel model, CancellationToken ct);
        Task<bool> DeleteMemberDetails(int memberId, CancellationToken ct=default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct);
    }
}
