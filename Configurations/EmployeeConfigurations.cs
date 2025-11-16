using Airline_Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Airline_Assignment.Configurations
{
    public class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            
            builder.HasMany(e => e.Qualifications)
                .WithOne(q => q.Employee)
                .HasForeignKey(q => q.EmployeeId)
                .IsRequired();
            builder.HasOne(e => e.Airline)
                .WithMany(a => a.Employees)
                .HasForeignKey(e=>e.AirlineId)
                .IsRequired();
        }
    }
}
