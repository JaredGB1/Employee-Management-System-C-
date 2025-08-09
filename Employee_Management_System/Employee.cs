using System;
using System.Runtime.InteropServices;

namespace EmployeeManagement
{
    //Base class for Person to inherit it to create Employee
    public abstract class Person
    {
        public string? Name { get; set; }
        public int Age { get; set; }
        public abstract void DisplayInfo();
    }

    //Struct for Address
    public struct Address
    {
        public string Street;
        public string City;
        public string State;
        public override string ToString()
        {
            return $"{Street}, {City}, {State}";
        }
    }
    //Employee class inheriting from Person
    //It contains properties for EmployeeId and Address
    public class Employee : Person
    {
        public int EmployeeId { get; set; }
        public Address Address { get; set; }
        //function to display employee information
        //It overrides the DisplayInfo method from Person class
        public override void DisplayInfo()
        {
            Console.WriteLine($"ID: {EmployeeId}, Name: {Name}, Age: {Age}, Address: {Address}");
        }
        //function to convert Employee object to CSV format
        //It returns a string in CSV format containing EmployeeId, Name, Age, Street, City, and State
        public string ToCsv()
        {
            return $"{EmployeeId},{Name},{Age},{Address.Street},{Address.City},{Address.State}";
        }
        //function to create an Employee object from a CSV line
        //It splits the CSV line by commas and parses the values to create an Employee object
        public static Employee FromCsv(string csvLine)
        {
            var values = csvLine.Split(',');
            // Ensure there are enough parts in the CSV line
            if (values.Length < 6)
                throw new ArgumentException("Invalid CSV format for Employee");
            return new Employee
            {
                EmployeeId = int.Parse(values[0]),
                Name = values[1],
                Age = int.Parse(values[2]),
                Address = new Address
                {
                    Street = values[3],
                    City = values[4],
                    State = values[5]
                }
            };
        }
    }
}

