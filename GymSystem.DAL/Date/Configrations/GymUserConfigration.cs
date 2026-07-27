using GymSystem.DAL.Date.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Date.Configrations
{
    public class GymUserConfigration<T> : IEntityTypeConfiguration<T> where T : GymUser
    {
        public void Configure(EntityTypeBuilder<T> builder)
        {
            builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(x => x.Email).HasColumnType("varchar").HasMaxLength(100);

            builder.HasIndex (x => x.Email).IsUnique();
            builder.HasIndex(x => x.Phone).IsUnique();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint(
                    "EmailCheck",
                    "Email Like '%_@_%._%'");

                tb.HasCheckConstraint(
                    "PhoneCheck",
                    "Phone Like '010%' or Phone Like '011%' or Phone Like '012%' or Phone Like '015%' ");
            });

            builder.OwnsOne(x => x.Address, address =>
            {
                address.Property(a => a.City).HasColumnType("varchar").HasMaxLength(30);
                address.Property(a => a.Street).HasColumnType("varchar").HasMaxLength(30);
                
            }); 

        }
    }
}
