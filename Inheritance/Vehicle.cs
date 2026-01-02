using System;

class Vehicle
{
    internal int maxSpeed;
    internal string fuelType;

    public Vehicle(int maxSpeed, string fuelType)
    {
        this.maxSpeed = maxSpeed;
        this.fuelType = fuelType;   
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"vehicle max speed is {maxSpeed}\nand its fuel type is: {fuelType}");
    }
}

class Car : Vehicle
{
    internal int seatCapacity;

    public Car(int maxSpeed, string fuelType,int seatCapacity) : base(maxSpeed, fuelType)
    {
        this.seatCapacity = seatCapacity;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"car max speed is {maxSpeed}\nand its fuel type is: {fuelType}\nand its seat capacity is: {seatCapacity}\n");
    }
}

class Truck : Vehicle
{
    internal int payloadCapacity;

    public Truck(int maxSpeed, string fuelType, int payloadCapacity) : base(maxSpeed, fuelType)
    {
        this.payloadCapacity = payloadCapacity;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"truck max speed is {maxSpeed}\nand its fuel type is: {fuelType}\nand its payload capacity is: {payloadCapacity}\n");
    }
}

class MotorCycle : Vehicle
{
    internal bool hasSidecar;

    public MotorCycle(int maxSpeed, string fuelType, bool hasSidecar) : base(maxSpeed, fuelType)
    {
        this.hasSidecar = hasSidecar;
    }

    public override void DisplayInfo()
    {
        Console.WriteLine($"motro cycle max speed is {maxSpeed}\nand its fuel type is: {fuelType}\n and its side caris: {hasSidecar}");
    }
}