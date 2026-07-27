using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Models
{
    public class Category : BaseEntity
    {
        public string CategoryName { get; set; }= default!;

        #region Realtion
        public ICollection<Session> Sessions { get; set; } = default!;
        #endregion

    }
}
