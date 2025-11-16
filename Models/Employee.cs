using Airline_Assignment.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Airline_Assignment.Models
{
    public class Employee
    {
        public int Id { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Address { get; set; }
        [Required]
        public int BirthDay { get; set; }
        [Required]
        public int BirthMonth { get; set; }
        [Required]
        public int BirthYear { get; set; }
        [Required]
        public Gender Gender { get; set; }
        [Required]
        public string Position { get; set; }

        [InverseProperty(nameof(EmployeeQualifications.Employee))]
        public ICollection<EmployeeQualifications> Qualifications { get; set; } = [];
        [Required]
        [InverseProperty(nameof(Airline.Employees))]
        public int AirlineId { get; set; }
        public Airline Airline { get; set; }


    }
}
