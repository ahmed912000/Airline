using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Airline_Assignment.Models
{
    public class Phone
    {
        public int Id { get; set; }
        [Required]
        public string Number { get; set; }
        [Required]
        [InverseProperty(nameof(Airline.Phones))]
        public int AirlineId { get; set; }
        public Airline Airline { get; set; }
    }
}
