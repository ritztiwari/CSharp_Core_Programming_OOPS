interface IRefuelable
{
    void Refuel();
}

class Vehicle1
{
    public string model;
    public int maxSpeed;

    public Vehicle1(string model, int maxSpeed)
    {
        this.model = model;
        this.maxSpeed = maxSpeed;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Model: {model}");
        Console.WriteLine($"Max Speed: {maxSpeed}");
    }
}

class ElectricVehicle : Vehicle1
{
    public ElectricVehicle(string model, int maxSpeed) : base(model, maxSpeed) { }

    public void Charge()
    {
        DisplayInfo();
        Console.WriteLine("Vehicle Type: Electric");
        Console.WriteLine("Action: Charging battery");
        Console.WriteLine();
    }
}

class PetrolVehicle : Vehicle1, IRefuelable
{
    public PetrolVehicle(string model, int maxSpeed) : base(model, maxSpeed) { }

    public void Refuel()
    {
        DisplayInfo();
        Console.WriteLine("Vehicle Type: Petrol");
        Console.WriteLine("Action: Refueling tank");
        Console.WriteLine();
    }
}