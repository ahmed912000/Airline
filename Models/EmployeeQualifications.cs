using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Airline_Assignment.Models
{
    
    public class EmployeeQualifications
    {
        public int Id { get; set; }
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        public string Qualification {  get; set; }

        [ForeignKey(nameof(EmployeeId))]
        [InverseProperty(nameof(Employee.Qualifications))]
        public Employee Employee { get; set; }
    }
}
