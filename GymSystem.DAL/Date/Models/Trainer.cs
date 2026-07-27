using GymSystem.DAL.Date.Models.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Models
{
    public class Trainer : GymUser
    {
        public Speciality Speciality { get; set; }
        #region  Realtionship
        public ICollection<Session> Sessions { get; set; } = default!;

        #endregion
    }
}
