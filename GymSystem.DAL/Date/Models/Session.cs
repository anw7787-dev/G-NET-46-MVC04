using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Models
{
    public class Session : BaseEntity
    {
        public string Description { get; set; } = default!;
        public int Capacity { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndDate { get; set; }

        #region Realtion
        public Trainer Trainer { get; set; } = default!;
        public int TrainerId { get; set; } 
        public Category Category { get; set; } = default!;
        public int CategoryId { get; set; }
        public ICollection<Booking> SessionMembers { get; set; } = default!;
        

        #endregion

    }
}
