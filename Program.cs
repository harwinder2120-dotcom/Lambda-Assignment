using System;
using System.Collections.Generic;
using System.Linq;   // Needed for lambda expressions (Where, ToList, etc.)

class Program
{
    static void Main(string[] args)
    {
        // -------------------------------------------------------------
        // Create a list of 10 employees. At least two must be named Joe.
        // -------------------------------------------------------------
        List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 1, FirstName = "Joe", LastName = "Smith" },
            new Employee { Id = 2, FirstName = "Joe", LastName = "Johnson" },
            new Employee { Id = 3, FirstName = "Mary", LastName = "Brown" },
            new Employee { Id = 4, FirstName = "Sam", LastName = "Davis" },
            new Employee { Id = 5, FirstName = "Linda", LastName = "Wilson" },
            new Employee { Id = 6, FirstName = "Paul", LastName = "Taylor" },
            new Employee { Id = 7, FirstName = "Sarah", LastName = "Miller" },
            new Employee { Id = 8, FirstName = "James", LastName = "Anderson" },
            new Employee { Id = 9, FirstName = "Karen", LastName = "Thomas" },
            new Employee { Id = 10, FirstName = "Mike", LastName = "White" }
        };

        // -------------------------------------------------------------
        // 1. Using a foreach loop, create a list of employees named "Joe".
        // -------------------------------------------------------------
        List<Employee> joeListForeach = new List<Employee>();

        foreach (Employee emp in employees)
        {
            // Check if the employee's first name is Joe.
            if (emp.FirstName == "Joe")
            {
                joeListForeach.Add(emp);
            }
        }

        // Print results from foreach loop.
        Console.WriteLine("Employees named Joe (foreach loop):");
        foreach (Employee joe in joeListForeach)
        {
            Console.WriteLine(joe.FirstName + " " + joe.LastName);
        }

        Console.WriteLine(); // Blank line for readability.

        // -------------------------------------------------------------
        // 2. Using a lambda expression to get all employees named Joe.
        // -------------------------------------------------------------
        List<Employee> joeListLambda = employees
            .Where(emp => emp.FirstName == "Joe")
            .ToList();

        Console.WriteLine("Employees named Joe (lambda expression):");
        foreach (Employee joe in joeListLambda)
        {
            Console.WriteLine(joe.FirstName + " " + joe.LastName);
        }

        Console.WriteLine();

        // -------------------------------------------------------------
        // 3. Using a lambda expression to get employees with Id > 5.
        // -------------------------------------------------------------
        List<Employee> idGreaterThanFive = employees
            .Where(emp => emp.Id > 5)
            .ToList();

        Console.WriteLine("Employees with Id > 5:");
        foreach (Employee emp in idGreaterThanFive)
        {
            Console.WriteLine(emp.Id + " - " + emp.FirstName + " " + emp.LastName);
        }

        // Keep console open.
        Console.WriteLine("\nPress Enter to exit.");
        Console.ReadLine();
    }
}
