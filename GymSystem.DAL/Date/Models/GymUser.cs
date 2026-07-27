using GymSystem.DAL.Date.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Models
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; }= default!;
        public string Phone { get; set; } = default!;
        public DateTime DateOfBirth { get; set; }
        public Address Address { get; set; } = default!;
        public Gender Gender { get; set; }
    }
    [Owned]
    public class Address
    {
        public string Street { get; set; } = default!;
        public string City { get; set; } = default!;
        public int BuildingNumber { get; set; }
    }
}
