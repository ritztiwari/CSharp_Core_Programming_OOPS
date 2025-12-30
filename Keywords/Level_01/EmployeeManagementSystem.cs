using System;

internal class EmployeeManagementSystem 
{
    //fields
    public static string companyName = "Acess Meditech";
    public string name;
    public readonly string id;
    public string designation;
    public static int totalEmployees;

    //parameterised constructor call
    public EmployeeManagementSystem(string name, string id, string designation)
    {
        this.name = name;
        this.id = id;
        this.designation = designation;
        totalEmployees++;
    }

    //static methods to display total employees.
    public static void DisplayTotalEmployees()
    {
        Console.WriteLine($"total employees in the company are: {totalEmployees}");
    }

    //display output
    public void DisplayEmployeeManagementSystemDetails()
    {
        Console.WriteLine($"name is: {name} \nid is: {id} \ndesignation is: {designation}\n");
    }
}
