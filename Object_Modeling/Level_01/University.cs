public class University
{
    public string Name;
    public List<Departmentt> Departmentts; // Composition relationship
    public List<Faculty> Faculties; // Aggregation relationship
    public University(string name)
    {
        Name = name;
        Departmentts = new List<Departmentt>();
        Faculties = new List<Faculty>();
    }
    // Method to add a faculty member ensuring they can exist independently
    public void AddFaculty(Faculty faculty)
    {
        Faculties.Add(faculty);
    }
    // Method to add a department to ensure that when a University is deleted, its departments are also deleted
    public void AddDepartment(string deptName)
    {
        Departmentts.Add(new Departmentt(deptName));
    }
    // method to display university details
    public void DisplayDetails()
    {
        Console.WriteLine($"University: {Name}");
        foreach (var dept in Departmentts)
        {
            Console.WriteLine($"- Department: {dept.Name}");
        }
        foreach (var fac in Faculties)
        {
            Console.WriteLine($"- Faculty: {fac.Name}");
        }
    }
}

// Department class
public class Departmentt
{
    public string Name;
    public Departmentt(string name)
    {
        Name = name;
    }
}

// Faculty class
public class Faculty
{
    public string Name;
    public Faculty(string name)
    {
        Name = name;
    }
}