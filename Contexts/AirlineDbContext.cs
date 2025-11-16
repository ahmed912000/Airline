using Airline_Assignment.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Airline_Assignment.Contexts
{
    public class AirlineDbContext:DbContext
    {
        public AirlineDbContext():base()
        {
            
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=AirlineDb;Trusted_Connection=True;TrustServerCertificate=True")
                .LogTo(Console.WriteLine,Microsoft.Extensions.Logging.LogLevel.Information);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AirlineDbContext).Assembly);
        }
        public DbSet<Employee> Employees    { get; set; }
        public DbSet<Airline> Airlines    { get; set; }
        public DbSet<Phone> Phones    { get; set; }
        public DbSet<EmployeeQualifications> EmployeeQualifications    { get; set; }
        public DbSet<Transaction> transactions { get; set; }
        public DbSet<AirCraft> AirCrafts { get; set; }
        public DbSet<Route> Routes { get; set; }
        public DbSet<AirCraftRoutes> AirCraftRoutes { get; set; }

        
    }
}
