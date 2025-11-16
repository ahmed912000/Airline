using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Airline_Assignment.Models
{
    public class AirCraft
    {
        public int Id { get; set; }
        [Required]
        public string Model { get; set; }
        [Required]
        public int Capacity { get; set; }
        [Required]
        public Crew Crew { get; set; }

        [InverseProperty(nameof(Airline.AirCrafts))]
        public int AirlineId { get; set; }
        public Airline Airline { get; set; }
        public ICollection<AirCraftRoutes> AirCraftRoutes { get; set; } = [];


    }
}
