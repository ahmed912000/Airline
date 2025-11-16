using Airline_Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Airline_Assignment.Configurations
{
    internal class AirCraftRoutesConfigurations : IEntityTypeConfiguration<AirCraftRoutes>
    {
        public void Configure(EntityTypeBuilder<AirCraftRoutes> builder)
        {
            builder.HasKey(a => new { a.AirCraftId, a.RouteId });
                
            builder
                .HasOne(ar => ar.AirCraft)
                .WithMany(a => a.AirCraftRoutes)
                .HasForeignKey(ar => ar.AirCraftId);
            builder
                .HasOne(ar => ar.Route)
                .WithMany(r => r.AirCraftRoutes)
                .HasForeignKey(ar => ar.RouteId);
            builder
                .Property(ar => ar.Price)
                .HasColumnType("decimal(18,2)");
        }
    }
}
