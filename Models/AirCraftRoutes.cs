using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Airline_Assignment.Models
{
    [PrimaryKey(nameof(AirCraftId),nameof(RouteId))]
    public class AirCraftRoutes
    {
        
        public int AirCraftId { get; set; }
        public int RouteId { get; set; }
        [Required]
        public int Num_of_Passengers { get; set; }
        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        [Required]
        public DateTime Departure { get; set; }
        [Required]
        public DateTime Arrival { get; set; }
        [NotMapped]
        public TimeSpan Duration => Arrival - Departure;
        [InverseProperty(nameof(AirCraft.AirCraftRoutes))]
        public AirCraft AirCraft { get; set; }
        [InverseProperty(nameof(Route.AirCraftRoutes))]
        public Route Route { get; set; }

    }
}
