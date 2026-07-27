using GymSystem.BLL.Service.InterFaces;
using GymSystem.BLL.ViewModels.MemberViewModels;
using GymSystem.DAL.Date.Models;
using GymSystem.DAL.Repostories.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Text;

namespace GymSystem.BLL.Service.Classes
{
    public class MemberService : IMemeberService
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        } 

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var emailexist = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Email == model.Email, ct);
            var phoneexist = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.Phone == model.Phone, ct);
            if (emailexist || phoneexist) return false;
            var member = new Member()
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                Address = new Address()
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street
                },
                HealthRecord = new HealthRecord()
                {
                    Height = model.HealthRecordViewModel.Height,

                    Weight = model.HealthRecordViewModel.Weight,
                    Note = model.HealthRecordViewModel.Note,
                    BloodType=model.HealthRecordViewModel.BloodType


                }
            };

            _unitOfWork.GetRepository<Member>().AddAsync(member);
            var result = await _unitOfWork.SaveChangesAsync(ct)
            return result > 0;



        }

        public Task<bool> DeleteMemberDetails(int memberId, CancellationToken ct = default)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member is null) return false;
            var hasFutureBooking = await _unitOfWork.GetRepository<Booking>().AnyAsync(x => x.MemberId == memberid && x.Session.StartDate > DateTime.Now, ct);        
            if (hasFutureBooking) return false;
            _unitOfWork.GetRepository<Member>().DeleteAsync(member);
            var result = await _unitOfWork.SaveChangesAsync(ct)
            return result > 0
        }

        public async Task<IEnumerable<MemberViewModels>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync();
            if (members == null || !members.Any()) return Enumerable.Empty<MemberViewModels>();

            return members.Select(m => new MemberViewModels
            {
                Id = m.Id,
                Name = m.Name,
                Email = m.Email,
                Phone = m.Phone,
                Photo = m.Photo,
                Gender = m.Gender.ToString()
            }).ToList();
        }

        public async Task<string?> GetHealthRecordDetails(int id, CancellationToken ct)
        {
            var member= await _unitOfWork.GetRepository<HealthRecord>().GetByIdAsync(Memberid,ct);
            if (member is null) return null;
            else
                return new MemberToUpdateViewModel()
                {
                    Name = member.Name,
                    Phone = member.Phone,
                    Email = member.Email,
                    BuildingNumber = member.Address.BulidingNumber,
                    City = member.Address.City,
                    Street = member.Address.Street,
                    Photo = member.Photo
                     
                };
        }

        public async Task<MemberViewModels?> GetMemberDetailsById(int Memberid, CancellationToken ct = default)
        {
            var member = await_unitOfWork.GetRepository<Member>().GetByIdAsync(Memberid, ct);
            if (member == null) return null;
            var model = new MemberViewModels()
            {
                Name = member.Name,
                Phone = member.Phone,
                DateOfBirth = member.DateOfBirth.ToShortDateString(),
                Gender = member.Gender.ToString(),
                Address = $"{member.Address.Street} {member.Address.BuildingNumber} {member.Address.City}",
            };
            var activemembership = await _membershipRepository.FirstOrDefaultAsync(x => x.MemberId == Memberid && x.EndDate > DateTime.Now);
            if (activemembership is not null)
            {
                var activeplan = await _planRepository.GetByIdAsync(activemembership.PlanId);
                model.planName = activeplan?.Name;
                model.MembershipStartDate = activemembership.CreatedAt.ToString();
                model.MembershipEndDate = activemembership.EndDate.ToString();
            } 
            return model;
        }

        public Task<HealthRecordViewModel?> GetMemberHealthRecordById(int Memberid, CancellationToken ct = default)
        {
            var record = await _healthrecordRepository.FirstOrDefaultAsync(x => x.MemberId == MemberId);
            if (record is null) return null;
            else
                return new HealthRecordViewModel()
                {
                    Height = record.Height,
                    Weight = record.Weight,
                    BloodType = record.BloodType,
                    Note = record.Note
                };
        }

        public Task<MemberToUpdateViewModel?> GetMemberToUpdate(int Memberid, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> UpdateMemberData(MemberToUpdateViewModel model, CancellationToken cancellationToken = default)
        {
            var member = await _memberRepository.GetByIdAsync(id, cancellationToken);
            if (member is null) return false;
            var emailexist = await _unitOfWork.GetRepository < Member > ().AnyAsync(x => x.Email == model.Email && x.Id != id);
            var phoneexist = await _unitOfWork.GetRepository< Member().AnyAsync(x => x.Phone == model.Phone && x.Id != id);
            if (emailexist || phoneexist) return false;
            member.Email = model.Email;
            member.Phone = model.Phone;
            member.Address.Street = model.Street;
            member.Address.BulidingNumber = model.BuildingNumber;
            member.Address.City = model.City;
            member.UpdatedAt = DateTime.Now;
            _unitOfWork.GetRepository<Member>().DeleteAsync(member);
            var result = await _unitOfWork.SaveChangesAsync( )
            return result > 0
        }

        
    }
               
}
