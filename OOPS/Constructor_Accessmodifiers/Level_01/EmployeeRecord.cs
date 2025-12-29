using System;

public class EmployeeRecord
{
    public long employeeId;
    protected string department;
    private double salary;

    public EmployeeRecord(long employeeId, string department, double salary)
    {
        this.employeeId = employeeId;
        this.department = department;
        this.salary = salary;
    }

    public double GetSalary() { return salary; }

    public void SetSalary(double salary) { this.salary = salary; }

    public void DisplayEmployeeRecord()
    {
        Console.WriteLine($"employee id is: {employeeId} \nemployee department is: {department} \nemployee salary: {salary}");
    }
}

class Manager : EmployeeRecord
{
    public Manager(long employeeId, string department, double salary) : base(employeeId,department,salary)
    {
    }

    public long GetEmployeeId()
    {
        return employeeId;
    }

    public string GetDepartment()
    {
        return department;
    }
}
