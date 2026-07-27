namespace GymSystem.DAL.Date.Models
{
    public class Plan : BaseEntity
    {
        

        public string Name { get; set;   } = default!;

        public string Description { get; set; } = default!;

        public int DurationDays { get; set; } 


        public decimal Price { get; set; } 
        
        public bool IsActive { get; set; }

        #region Realtion
        public ICollection<Menbership> PlanMenber { get; set; } = default!;

        #endregion


    }
}
