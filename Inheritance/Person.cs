class Person
{
    public string name;
    public int age;

    public Person(string name, int age)
    {
        this.name = name;
        this.age = age;
    }

    public void displayBasicInfo()
    {
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Age: {age}");
    }
}

class Teacher : Person
{
    public string subject;

    public Teacher(string name, int age, string subject) : base(name, age)
    {
        this.subject = subject;
    }

    public void displayRole()
    {
        displayBasicInfo();
        Console.WriteLine($"Role: Teacher");
        Console.WriteLine($"Subject: {subject}");
        Console.WriteLine();
    }
}

class Student : Person
{
    public string grade;

    public Student(string name, int age, string grade) : base(name, age)
    {
        this.grade = grade;
    }

    public void displayRole()
    {
        displayBasicInfo();
        Console.WriteLine($"Role: Student");
        Console.WriteLine($"Grade: {grade}");
        Console.WriteLine();
    }
}

class Staff : Person
{
    public string department;

    public Staff(string name, int age, string department) : base(name, age)
    {
        this.department = department;
    }

    public void displayRole()
    {
        displayBasicInfo();
        Console.WriteLine($"Role: Staff");
        Console.WriteLine($"Department: {department}");
        Console.WriteLine();
    }
}