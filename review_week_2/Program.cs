using System;

internal class Program
{
    internal static void Main(string[] args)
    {
        FleetMonitor f = new FleetMonitor();
        f.Allocate();

        Vehicle vehicle1 = new Truck("truck", 12000);
        Vehicle vehicle2 = new Truck("car", 15000);

        int maintainenceCost = vehicle1.CalculateMaintainance(vehicle1.Distance);
        Console.WriteLine($"vehicle type: {vehicle1.VehicleType}");
        Console.WriteLine($"vehicle type: {maintainenceCost}\n");

        int maintainenceCost2 = vehicle2.CalculateMaintainance(vehicle2.Distance);
        Console.WriteLine($"vehicle type: {vehicle2.VehicleType}");
        Console.WriteLine($"vehicle maintainance cost: {maintainenceCost2}");

        f.Dessolve();
    }
}