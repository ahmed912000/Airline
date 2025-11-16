using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Airline_Assignment.Models
{
    public class Route
    {
        public int Id { get; set; }
        [Required]
        public string Classification { get; set; }
        [Required]
        public string Orgin { get; set; }
        [Required]
        public string Destination { get; set; }
        [Required]
        public double Distance { get; set; }
        public ICollection<AirCraftRoutes> AirCraftRoutes { get; set; } = [];

    }
}
