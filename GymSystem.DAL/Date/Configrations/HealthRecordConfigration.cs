using GymSystem.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Configrations
{
    public class HealthRecordConfigration : IEntityTypeConfiguration<HealthRecord>

    {
        public void Configure(EntityTypeBuilder<HealthRecord> builder)
        {
            builder.Property(x => x.BloodType).HasMaxLength(5);
            builder.Property(x => x.Note).HasMaxLength(500);
        }
    }
}
