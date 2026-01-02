interface IWorker
{
    void PerformDuties();
}

class Person1
{
    public string name;
    public int id;

    public Person1(string name, int id)
    {
        this.name = name;
        this.id = id;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {name}");
        Console.WriteLine($"Id: {id}");
    }
}

class Chef : Person1, IWorker
{
    public Chef(string name, int id) : base(name, id) { }

    public void PerformDuties()
    {
        DisplayInfo();
        Console.WriteLine("Role: Chef");
        Console.WriteLine("Duties: Cooking food");
        Console.WriteLine();
    }
}

class Waiter : Person1, IWorker
{
    public Waiter(string name, int id) : base(name, id) { }

    public void PerformDuties()
    {
        DisplayInfo();
        Console.WriteLine("Role: Waiter");
        Console.WriteLine("Duties: Serving customers");
        Console.WriteLine();
    }
}