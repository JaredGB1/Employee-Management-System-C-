using System;
using System.Runtime.InteropServices;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using EmployeeManagement;
class Program
{
    static string filePath = "employees.csv";
    static List<Employee> employees = new List<Employee>();
    static void Main(string[] args)
    {
        Console.WriteLine("Welcome to the Employee Management System");
        //Loading existing employees from file
        LoadEmployeesFromFile();
        // Displaying the menu
        ShowMenu();
    }
    //Function to display the menu and handle user input
    static void ShowMenu()
    {
        while (true)
        {
            Console.WriteLine("1. Add Employee to the file");
            Console.WriteLine("2. Edit Employee");
            Console.WriteLine("3. Display Employees");
            Console.WriteLine("4. Delete Employee");
            Console.WriteLine("5. Exit");
            Console.Write("Select an option: ");
            string? choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    AddEmployee();
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    break;
                case "2":
                    EditEmployee();
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    break;
                case "3":
                    DisplayEmployees();
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    break;
                case "4":
                    DeleteEmployee();
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                    break;
                case "5":
                    SaveEmployeesToFile();
                    Console.WriteLine("Exiting...");
                    return;
                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    break;
            }
        }
    }
    //Function to add a new employee
    static void AddEmployee()
    {
        int id;
        while (true)
        {
            //Checking if the ID is a positive integer
            Console.Write("Enter Employee ID: ");
            if (int.TryParse(Console.ReadLine(), out id) && id > 0)
                break;
            Console.WriteLine("Invalid ID. Please enter a positive number.");
        }
        string name;
        while (true)
        {
            Console.Write("Enter Name: ");
            name = Console.ReadLine() ?? "";
            //Checking if the name is not empty
            if (!string.IsNullOrWhiteSpace(name))
                break;
            Console.WriteLine("Name cannot be empty. Please enter a valid name.");
        }
        int age;
        while (true)
        {
            //checking if the age is a positive integer
            Console.Write("Enter Age: ");
            if (int.TryParse(Console.ReadLine(), out age) && age > 0)
                break;
            Console.WriteLine("Invalid age. Please enter a positive number.");
        }
        string street;
        while (true)
        {
            //checking if the street is not empty
            Console.Write("Enter Street: ");
            street = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(street))
                break;
            Console.WriteLine("Street cannot be empty. Please enter a valid street.");
        }
        string city;
        while (true)
        {
            //checking if the city is not empty
            Console.Write("Enter City: ");
            city = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(city))
                break;
            Console.WriteLine("City cannot be empty. Please enter a valid city.");
        }
        string state;
        while (true)
        {
            //checking if the state is not empty
            Console.Write("Enter State:");
            state = Console.ReadLine() ?? "";
            if (!string.IsNullOrWhiteSpace(state))
                break;
            Console.WriteLine("State cannot be empty. Please enter a valid state.");
        }
        //Creating a new employee object and adding it to the list
        Employee employee = new Employee
        {
            EmployeeId = id,
            Name = name,
            Age = age,
            Address = new Address { Street = street, City = city, State = state }
        };

        employees.Add(employee);
        Console.WriteLine("Employee added successfully.");
    }
    // Function to edit an existing employee
    static void EditEmployee()
    {
        int id;
        while (true)
        {
            //checking if the ID is a positive integer
            Console.Write("Enter Employee ID to Edit: ");
            if (int.TryParse(Console.ReadLine(), out id) && id > 0)
                break;
            Console.WriteLine("Invalid ID. Please enter a positive number.");
        }
        var employee = employees.FirstOrDefault(e => e.EmployeeId == id);
        //if the employee is found, prompt for new details
        if (employee != null)
        {
            while (true)
            {
                //checking if the name is not empty
                Console.Write("Enter New Name: ");
                employee.Name = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(employee.Name))
                    break;
                Console.WriteLine("Name cannot be empty. Please enter a valid name.");
            }
            int age;
            while (true)
            {
                //checking if the age is a positive integer
                Console.Write("Enter New Age: ");
                if (int.TryParse(Console.ReadLine(), out age) && age > 0)
                {
                    employee.Age = age;
                    break;
                }
                Console.WriteLine("Invalid age. Please enter a positive number.");
            }
            string street;
            while (true)
            {
                //checking if the street is not empty
                Console.Write("Enter New Street: ");
                street = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(street))
                    break;
                Console.WriteLine("Street cannot be empty. Please enter a valid street.");
            }
            string city;
            while (true)
            {
                //checking if the city is not empty
                Console.Write("Enter New City: ");
                city = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(city))
                    break;
                Console.WriteLine("City cannot be empty. Please enter a valid city.");
            }
            string state;
            while (true)
            {
                //checking if the state is not empty
                Console.Write("Enter New State:");
                state = Console.ReadLine() ?? "";
                if (!string.IsNullOrWhiteSpace(state))
                    break;
                Console.WriteLine("State cannot be empty. Please enter a valid state.");
            }
            employee.Address = new Address { Street = street, City = city, State = state };
            // Update the employee in the list
            var index = employees.FindIndex(e => e.EmployeeId == id);
            Console.WriteLine("Employee updated successfully.");
        }
        //if the employee is not found, display a message 
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }
    // Function to display all employees
    static void DisplayEmployees()
    {
        if (employees.Count == 0)
        {
            Console.WriteLine("No employees to display.");
            return;
        }
        foreach (var employee in employees)
        {
            employee.DisplayInfo();
        }
    }
    // Function to delete an employee
    static void DeleteEmployee()
    {
        int id;
        while (true)
        {
            //checking if the ID is a positive integer
            Console.Write("Enter Employee ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out id) && id > 0)
                break;
            Console.WriteLine("Invalid ID. Please enter a positive number.");
        }
        var employee = employees.FirstOrDefault(e => e.EmployeeId == id);
        //if the employee is found, remove it from the list
        if (employee != null)
        {
            employees.Remove(employee);
            Console.WriteLine("Employee deleted successfully.");
        }
        //if the employee is not found, display a message
        else
        {
            Console.WriteLine("Employee not found.");
        }
    }
    // Function to save employees to a file
    static void SaveEmployeesToFile()
    {
        using (StreamWriter writer = new StreamWriter(filePath))
        {
            foreach (var employee in employees)
            {
                //using the ToCsv method to write each employee's data in CSV format
                writer.WriteLine(employee.ToCsv());
            }
        }
        Console.WriteLine("Employees saved to file.");
    }
    //function to load employees from a file
    static void LoadEmployeesFromFile()
    {
        if (File.Exists(filePath))
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    try
                    {
                        //using the FromCsv method to read each line and create an Employee object
                        var employee = Employee.FromCsv(line);
                        employees.Add(employee);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error reading employee data: {ex.Message}");
                    }
                }
            }
        }
        else
        {
            Console.WriteLine("No existing employee file found, starting a new file.");
        }
    }
}