using GymSystem.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Configrations
{
    public class BookingConfigration : IEntityTypeConfiguration<Booking>
    {
        public void Configure(EntityTypeBuilder<Booking> builder)
        {
            builder.Ignore(x => x.Id);
            builder.Property(c => c.CreatedAt).HasColumnType("BookingDate").HasDefaultValueSql("GETDATE()");
            builder.HasKey(x=> new { x.MemberId, x.SessionId });

        }
    }
}
