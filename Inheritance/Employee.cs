using System;

class Employee
{
    internal string name;
    internal int id;
    internal double salary;

    public Employee(string name,int id, double salary)
    {
        this.name = name;
        this.id = id;
        this.salary = salary;
    }

    public virtual void DisplayDetails()
    {
        Console.WriteLine($"Employee name: {name} \nhis id is: {id} \nand his salary: {salary}\n");
    }
}

class Manager : Employee
{
    internal int teamSize;

    public Manager(string name, int id, double salary,int teamSize) : base(name, id, salary)
    {
        this.teamSize = teamSize;
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"Manager name is: {name} \nhis id is: {id} \nand his salary: {salary} \nhis team size is: {teamSize}\n");
    }
}

class Developer : Employee
{
    internal string programmingLanguage;

    public Developer(string name, int id, double salary,string programmingLanguage) : base(name, id, salary)
    {
        this.programmingLanguage = programmingLanguage;
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"Developer's name is: {name} \nhis id is: {id} \nand his salary: {salary} \nhis programming languages is: {programmingLanguage}\n");
    }
}

class Intern : Employee
{
    internal int internshipDuration;

    public Intern(string name, int id, double salary, int internshipDuration) : base(name, id, salary)
    {
        this.internshipDuration = internshipDuration;
    }

    public override void DisplayDetails()
    {
        Console.WriteLine($"intern's name is: {name} \nhis id is: {id} \nand his salary: {salary} \nhis internship dueration is for {internshipDuration} months");
    }
}