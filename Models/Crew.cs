using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Airline_Assignment.Models
{
    [Owned]
    public class Crew
    {
        [Required]
        public string  Maj_Pilot { get; set; }
        [Required]
        public string Assis_Pilot { get; set; }
        [Required]
        public string  Host1 { get; set; }
        [Required]
        public string  Host2 { get; set; }
        

    }
}
