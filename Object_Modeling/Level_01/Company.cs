using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public class Company
{
    public string CompanyName;
    public List<Department> Departments; 
    public Company(string name)
    {
        CompanyName = name;
        Departments = new List<Department>();
    }
    public void AddDepartment(string deptName)
    {
        Departments.Add(new Department(deptName));
    }
    public void DisplayCompanyDetails()
    {
        Console.WriteLine("Company Name: " + CompanyName);
        foreach (var dept in Departments)
        {
            dept.DisplayEmployess();
        }
    }

}

public class Department
{
    public string DepartmentName;
    private List<Employee> Employees = new List<Employee>();
    public Department(string name)
    {
        this.DepartmentName = name;
        Employees.Add(new Employee("Employee-1"));
        Employees.Add(new Employee("Employee-2"));
    }

    public void DisplayEmployess()
    {
        Console.WriteLine("Department Name: " + DepartmentName);
        foreach (var emp in Employees)
        {
            Console.WriteLine(emp.Name);
        }
    }
}

public class Employee
{
    public string Name;
    public Employee(string name)
    {
        this.Name = name;
    }
}