using Airline_Assignment.Contexts;
using Airline_Assignment.Enums;
using Airline_Assignment.Models;
using System.Collections.Generic;

namespace Airline_Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new AirlineDbContext();
            //a,b

            //Airline airline = new Airline()
            //{
            //    Name = "EgyptAir",
            //    Contact_Person = "Ahmed Ali",
            //    Phones = [
            //    new Phone(){Number="0123456789"},
            //    new Phone(){Number="0113654789"},
            //    ],
            //    Address = "Cairo"
            //};
            //db.Add(airline);
            //db.SaveChanges();
            //Crew crew = new Crew() { Maj_Pilot = "Ahmed Samir", Assis_Pilot = "Karim Samir", Host1 = "Mohamed Ali", Host2 = "Ali Ahmed" };
            //AirCraft airCraft = new AirCraft() { Model = "Model01", Capacity = 180, AirlineId =airline.Id,Crew=crew };

            //db.Add(airCraft);

            //db.SaveChanges();
            //var airlineId = db.Airlines
            //    .Where(a => a.Name.Equals("EgyptAir"))
            //    .Select(a => a.Id).Distinct().ToList()[0];

            //c

            //Transaction transaction=new Transaction() { Amount=50000,Description= "Tickets",Date=DateTime.Now,AirlineId=airlineId };
            //db.transactions.Add(transaction);
            //db.SaveChanges();
            //var airlineId = db.Airlines
            //    .Where(a => a.Name.Equals("EgyptAir"))
            //    .Select(a => a.Id).Distinct().ToList()[0];
            //var emp1 = new Employee()
            //{
            //    Name = "A",
            //    Address = "Alex",
            //    Gender = Gender.Male,
            //    BirthDay = 9,
            //    BirthMonth = 1,
            //    BirthYear = 2000,
            //    Position = "manager",
            //    AirlineId= airlineId
            //};
            //db.Employees.Add(emp1);
            //db.SaveChanges();
            //EmployeeQualifications quali1= new EmployeeQualifications() {  EmployeeId=emp1.Id,Qualification="masters"};
            //EmployeeQualifications quali2= new EmployeeQualifications() {  EmployeeId=emp1.Id,Qualification="BHD"};
            //db.EmployeeQualifications.Add(quali1);
            //db.EmployeeQualifications.Add(quali2);

            //db.SaveChanges();

            //d 

            //var employees = db.Employees
            //    .Where(e => e.Airline.Name.Equals("EgyptAir"))
            //    .Select(e=>e.Name);
            //foreach (var e in employees)
            //{
            //    Console.WriteLine( e);
            //}

            //e

            //var transForEgAir = db.transactions
            //    .Where(t => t.Airline.Name.Equals("EgyptAir"))
            //    .Select(t => new
            //    {
            //        t.Id,
            //        t.Description,
            //        t.Amount
            //    });
            //foreach (var t in transForEgAir)
            //{
            //    Console.WriteLine(t.Id+"   -   "+t.Description+"   -   "+t.Amount);
            //}

            //f

            //var AirlinesEmployeeCount = db.Employees
            //    .GroupBy(g => g.Airline.Name)
            //    .Select(g => new
            //    {
            //        g.Key,
            //        count = g.Count()
            //    });

            //foreach (var a in AirlinesEmployeeCount)
            //{
            //    Console.WriteLine(a.Key+"   -   "+a.count);
            //}

            //g

            //var airCraftModel01 = db.AirCrafts
            //    .FirstOrDefault(a => a.Model.Equals("Model01"));
            //airCraftModel01.Capacity = 200;
            //db.SaveChanges();

            //h

            //var deletion = db.transactions
            //    .Where(t => t.Date.Year > 2020).ToList();
            //db.transactions.RemoveRange(deletion);
            //db.SaveChanges();

            //i

            //var Route = new Route() {Classification= "International",Distance=2400,Destination="Dubai",Orgin="Cairo" };
            //db.Routes.Add(Route);
            //db.SaveChanges();

            //j

            //var aircraftid = db.AirCrafts.Where(a => a.Model.Equals("Model01")).Select(a => a.Id).ToArray()[0];
            //var airarout=new AirCraftRoutes() { Num_of_Passengers=50,Arrival=DateTime.Today.AddHours(4),Departure=DateTime.Now,Price=3000,RouteId=Route.Id,AirCraftId=aircraftid};
            //db.AirCraftRoutes.Add(airarout);
            //db.SaveChanges();





        }
    }
}
