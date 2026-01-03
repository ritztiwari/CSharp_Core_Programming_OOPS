
using System;

abstract class Vehicle
{
    private string vehicleType;
    private int distance;

    public Vehicle(string vehicleType, int distance)
    {
        this.vehicleType = vehicleType;
        this.distance = distance;
    }

    public string VehicleType
    {
        get { return vehicleType; }
        set { vehicleType = value; }
    }

    public int Distance
    {
        get { return distance; }
        set { distance = value; }
    }

    public abstract int CalculateMaintainance(int distance);
}


class Truck : Vehicle
{
    public Truck(string vehicleType, int distance) : base(vehicleType, distance) { }

    public override int CalculateMaintainance(int distance)
    {
        return Distance * 2;
    }

    public void DisplayVehicleDetails()
    {
        Console.WriteLine($"Vehicle Type is: {VehicleType}");
        Console.WriteLine($"maintaince cost: {Distance}");
    }

}

class FleetMonitor
{
    public void Allocate()
    {
        Console.WriteLine("vehicle allocation starts");
    }

    public void Dessolve()
    {
        Console.WriteLine("vehicle allocation terminated");
    }
}
