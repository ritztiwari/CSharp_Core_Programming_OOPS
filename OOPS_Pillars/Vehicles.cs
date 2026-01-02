//8.Ride - Hailing Application
//Description: Develop a ride-hailing application.
//? Abstract Class:
//o Define an abstract class Vehicle with fields: vehicleId, driverName, and
//ratePerKm.
//o Add an abstract method CalculateFare(double distance).
//o Implement a concrete method GetVehicleDetails().
//? Subclasses:
//o Extend Vehicle into Car, Bike, and Auto.
//o Override CalculateFare() based on type-specific rates.
//? Interface:
//o Implement an interface IGPS.
//o Define methods GetCurrentLocation() and UpdateLocation().
//? Encapsulation:
//o Secure driver and vehicle details using private fields and properties.

//? Polymorphism:
//o Create a method that processes multiple vehicle types dynamically.
//o Calculate fares based on the Vehicle reference.

interface IGPS
{
    // interface methods
    string GetCurrentLocation();
    void UpdateLocation(string city);
}
public abstract class Vehicles
{
    //fields
    private string vehicleId;
    private string driverName;
    private int ratePerKm;

    //constructor call for base class
    public Vehicles(string vehicleId,string driverName, int ratePerKm)
    {
        this.vehicleId = vehicleId;
        this.driverName = driverName;
        this.ratePerKm = ratePerKm;
    }

    // getter and setter methods
    public string VehicleId
    {
        get { return vehicleId; }
        set { vehicleId = value; }
    }

    public string DriverName
    {
        get { return driverName; }
        set { driverName = value; }
    }

    public int RatePerKm
    {
        get { return  ratePerKm; }
        set { ratePerKm = value; }
    }

    //abstract method that will override.
    public abstract double CalculateFare(double distance);

    //displaying the detatils of vehicle.
    public void GetVehicleDetails()
    {
        Console.WriteLine($"Vehicle id: {vehicleId}");
        Console.WriteLine($"driver name is: {driverName}");
        Console.WriteLine($"rate per km: {ratePerKm}");
    }
}

class Cars : Vehicles , IGPS
{
    //fields
    private string city;

    // constructor for child class
    public Cars(string vehicleId, string driverName, int ratePerKm) : base(vehicleId, driverName, ratePerKm) { }

    //calculate fare for car rental.
    public override double CalculateFare(double distance)
    {
        //Console.WriteLine($"total distance covered: {RatePerKm * distance}");
        return RatePerKm * distance;
    }

    // location display
    public string GetCurrentLocation()
    {
        return city;
    }

    //location updation method
    public void UpdateLocation(string location)
    {
        city = location;
    }
}

class Bikes : Vehicles, IGPS
{
    //fields
    private string city;

    //constructor call for bikes
    public Bikes(string vehicleId, string driverName, int ratePerKm) : base(vehicleId, driverName, ratePerKm) { }

    //calculate fare for bike rental.
    public override double CalculateFare(double distance)
    {
        return RatePerKm * distance;
    }

    public string GetCurrentLocation()
    {
        return city;
    }

    public void UpdateLocation(string location)
    {
        city = location;
    }
}

class Auto : Vehicles, IGPS
{

    //fields
    private string city;

    //constructor call for bikes
    public Auto(string vehicleId, string driverName, int ratePerKm) : base(vehicleId, driverName, ratePerKm) { }

    //calculate fare for auto rental.
    public override double CalculateFare(double distance)
    {
        return RatePerKm * distance;
    }

    //location display
    public string GetCurrentLocation()
    {
        return city;
    }

    //location updation.
    public void UpdateLocation(string location)
    {
        city = location;
    }
}