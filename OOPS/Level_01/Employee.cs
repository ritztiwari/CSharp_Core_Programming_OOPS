using System;

internal class Employee
{
    // instance variables
    private string name;
    private int id;
    private double salary;

    // constructor call 
    internal Employee(string name,int id,int salary)
    {
        this.name = name;
        this.id = id;
        this.salary = salary;
    }

    // print method
    internal void DisplayDetails()
    {
        Console.WriteLine($"employee's name is {name}, his employee id is {id} and his income is {salary}");
    }
}