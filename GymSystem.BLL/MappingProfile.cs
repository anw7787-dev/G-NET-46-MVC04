using AutoMapper;
using AutoMapper.Execution;
using GymSystem.BLL.ViewModels.MemberViewModels;
using GymSystem.BLL.ViewModels.SessionsViewModel;
using GymSystem.DAL.Date.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.BLL
{
    public class MappingProfile : Profile
    {


        public MappingProfile()
        {
            MapMemeber();
            MapSession();


        }

        private void MapMemeber() 
        {
            CreateMap<Member, MemberViewModel>()
               .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BulidingNumber}-{src.Address.Street}-{src.Address.City}"))
               .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()));
            CreateMap<HealthRecord, HealthRecordViewModel>();

            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.HealthRecordViewModel, opt => opt.MapFrom(src => src.HealthRecord))
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BulidingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<Member, MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt, Igonre())
                .ForMember(dest => dest.photo, opt => opt, Igonre())
                 .AfterMap((src, dest) =>
                 {
                     dest.Address.BuildingNumber = src.BuildingNumber;
                     dest.Address.City = src.City;
                     dest.Address.Street = src.Street;
                 });


            CreateMap<CreateMemberViewModel, Member>()
     .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address
     {
         BuildingNumber = src.BuildingNumber,
         City = src.City,
         Street = src.Street
     }))
       .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => new HealthRecord
       {
           Height = src.HealthRecordViewModel.Height,
           Weight = src.HealthRecordViewModel.Weight,
           Note = src.HealthRecordViewModel.Note,
           BloodType = src.HealthRecordViewModel.BloodType
       }));

        }

        private void MapSession()
        {
            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Trainer, TrainerSelectViewModel>();
            CreateMap<Category, categorySelectViewModel>();

        }
    }
    
}
