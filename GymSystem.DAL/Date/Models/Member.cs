using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Models
{
    public class Member : GymUser
    {
        public string ? Photo { get; set; }

        #region REaltion
        public HealthRecord HealthRecord { get; set; } = default!;
        public ICollection<Menbership> Memberships { get; set; } = default!;
        public ICollection<Booking> MemberSessions { get; set; } = default!;

       

        #endregion
    }
}
