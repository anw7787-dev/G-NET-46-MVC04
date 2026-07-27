using GymSystem.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Configrations
{
    public class TrainerConfigration : GymUserConfigration<Trainer> ,IEntityTypeConfiguration<Trainer> 
    {
        public new void Configure(EntityTypeBuilder<Trainer> builder)
        {
            builder.Property(x => x.CreatedAt).HasColumnType("HireDate").HasDefaultValueSql("GETDATE()");
            base.Configure(builder);
        }
    }
}
