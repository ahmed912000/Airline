using Airline_Assignment.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Airline_Assignment.Configurations
{
    public class PhoneConfigurations : IEntityTypeConfiguration<Phone>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Phone> builder)
        {
            builder
                .HasOne(p => p.Airline)
                .WithMany(a => a.Phones)
                .HasForeignKey(a=>a.AirlineId)
                .IsRequired();
        }
    }
}
