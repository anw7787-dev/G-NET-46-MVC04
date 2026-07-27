using GymSystem.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Configrations
{
    public class MembershipConfigration : IEntityTypeConfiguration<Menbership>
    {
        public void Configure(EntityTypeBuilder<Menbership> builder)
        {
            builder.Property (m => m.Id);
            builder.Property(x => x.CreatedAt).HasColumnType("startDate").HasDefaultValueSql("GETDATE()");
        }
    }
}
