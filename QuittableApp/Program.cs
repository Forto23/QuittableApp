using System;

// Step 1: Define the interface
interface IQuittable
{
    void Quit(); // Method that any implementing class must have
}

// Step 2: Define the Employee class
class Employee : IQuittable
{
    public string FirstName { get; set; } // Employee first name
    public string LastName { get; set; }  // Employee last name

    // Constructor to initialize an employee
    public Employee(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    // Implement the Quit method from IQuittable
    public void Quit()
    {
        Console.WriteLine($"{FirstName} {LastName} has quit the company.");
    }
}

// Step 3: Main program
class Program
{
    static void Main(string[] args)
    {
        // Create an employee object
        Employee emp = new Employee("Fortunato", "Fernando");

        // Use polymorphism: treat the employee as IQuittable
        IQuittable quittableEmp = emp;

        // Call the Quit method
        quittableEmp.Quit();

        // Pause so we can see the output
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
