using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Airline_Assignment.Models;

public class Airline
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
    [Required]
    public string Contact_Person { get; set; }
    [Required]
    public string Address { get; set; }
    
    [InverseProperty(nameof(Employee.Airline))]
    public ICollection<Employee> Employees { get; set; } = [];
    [InverseProperty(nameof(Phone.Airline))]
    public ICollection<Phone> Phones { get; set; }
    [InverseProperty(nameof(Transaction.Airline))]
    public ICollection<Transaction> Transactions { get; set; } = [];
    [InverseProperty(nameof(AirCraft.Airline))]
    public ICollection<AirCraft> AirCrafts { get; set; } = [];
}
