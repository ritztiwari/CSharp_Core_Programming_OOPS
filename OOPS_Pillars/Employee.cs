//1.Employee Management System
//Description: Build an employee management system with the following requirements:
//? Use an abstract class Employee with fields like employeeId, name, and baseSalary.
//? Provide an abstract method CalculateSalary() and a concrete method
//DisplayDetails().
//? Create two subclasses: FullTimeEmployee and PartTimeEmployee, implementing
//CalculateSalary() based on work hours or fixed salary.
//? Use encapsulation to restrict direct access to fields and provide properties for access.
//? Create an interface IDepartment with methods like AssignDepartment() and
//GetDepartmentDetails().
//? Ensure polymorphism by processing a list of employees and displaying their details
//using the Employee reference.

public interface IDepartment
{
    //methods to implement the functionalities.
    void AssignDepartment(string department);
    void GetDepartmentDetails();
}

public abstract class Employee : IDepartment
{
    //fields.
    private int employeeId;
    private string name;
    protected double baseSalary;

    private string department;

    // getter and setter for employeeid;
    public int EmployeeId
    {
        get { return employeeId; }
        set
        {
            employeeId = value;
        }

    }

    // getter and setter for name;
    public string Name
    {
        get { return name; }
        set
        {
            name = value;
        }
    }

    //constructor call.
    public Employee(int empoyeeId,string name,double baseSalary)
    {
        this.employeeId = empoyeeId;
        this.name = name;
        this.baseSalary = baseSalary;
    }

    //abstract methods to calculate the salary in the child class.
    public abstract double CalculateSalary();

    public void DisplayDetails()
    {
        Console.WriteLine($"employee id: {employeeId}");
        Console.WriteLine($"name is: {name}");
        Console.WriteLine($"base salary is: {baseSalary}");
    }

    // implementing the assign department method to take input of department.
    public void AssignDepartment(string department) 
    {
        this.department = department;
    }

    //implementing the method to get department details.
    public void GetDepartmentDetails()
    {
        Console.WriteLine($"department is: {GetDepartmentDetails}");
    }

}

class FullTimeEmployee : Employee
{
    // constructor call for FullTimeEmplpyee
    public FullTimeEmployee(int empoyeeId, string name, double baseSalary) : base(empoyeeId, name, baseSalary) { }

    //return the base salary for full time employee.
    public override double CalculateSalary()
    {
        return baseSalary;
    }
}

public class PartTimeEmployee : Employee
{
    //fields
    private int hoursWorked;
    private double ratePerHour;

    //constructor call for the part time employee.
    public PartTimeEmployee(int id, string name, int hours, double rate)
        : base(id, name, 0)
    {
        hoursWorked = hours;
        ratePerHour = rate;
    }

    //calculate based on hours worked and rate per hour & return the base salary for part time employee.
    public override double CalculateSalary()
    {
        return hoursWorked * ratePerHour;
    }
}