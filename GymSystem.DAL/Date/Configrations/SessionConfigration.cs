using GymSystem.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Configrations
{
    public class SessionConfigration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            builder.ToTable(td =>
            {
                td.HasCheckConstraint("SessionCapacityCheck", "Capacity Between 1 And 25");
                td.HasCheckConstraint("SessionEndDate", "StartTime < EndDate");


                  
            });
            
        }
    }
}
