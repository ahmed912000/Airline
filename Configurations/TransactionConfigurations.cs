using Airline_Assignment.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Airline_Assignment.Configurations
{
    public class TransactionConfigurations : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder
                 .HasOne(t => t.Airline)
                 .WithMany(a => a.Transactions)
                 .HasForeignKey(t=>t.AirlineId)
                 .IsRequired();
            builder
                .Property(t => t.Amount)
                .HasColumnType("decimal(18,2)");
        }
    }
}
