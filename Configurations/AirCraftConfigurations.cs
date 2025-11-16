using Airline_Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Airline_Assignment.Configurations
{
    public class AirCraftConfigurations : IEntityTypeConfiguration<AirCraft>
    {
        public void Configure(EntityTypeBuilder<AirCraft> builder)
        {
            builder
                .OwnsOne(a => a.Crew, c =>
                {
                    c.Property(p => p.Assis_Pilot)
                    .IsRequired();
                    c.Property(p => p.Assis_Pilot)
                    .IsRequired();
                    c.Property(p => p.Host1)
                    .IsRequired();
                    c.Property(p => p.Host2)
                    .IsRequired();

                });
            builder
                .HasOne(a => a.Airline)
                .WithMany(al => al.AirCrafts)
                .HasForeignKey(ar => ar.AirlineId);

        }
    }
}
