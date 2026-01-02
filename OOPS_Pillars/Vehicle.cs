//3.Vehicle Rental System
//Description: Design a system to manage vehicle rentals:
//● Define an abstract class Vehicle with fields like vehicleNumber, type, and rentalRate.
//● Add an abstract method CalculateRentalCost(int days).
//● Create subclasses Car, Bike, and Truck with specific implementations of
//CalculateRentalCost().
//● Use an interface IInsurable with methods CalculateInsurance() and
//GetInsuranceDetails().
//● Apply encapsulation to restrict access to sensitive details like insurance policy
//numbers.
//● Demonstrate polymorphism by iterating over a list of vehicles and calculating rental and
//insurance costs for each.

// Interface that defines insurance-related operations
// Any vehicle that supports insurance must implement these methods
public interface IInsurable
{
    // Calculates insurance cost based on number of rental days
    double CalculateInsurance(int days);

    // Displays insurance-related information
    void GetInsuranceDetails();
}


// Abstract base class representing a general vehicle
public abstract class Vehicle
{
    // Private fields protect vehicle and insurance data (Encapsulation)
    private string vehicleNumber;
    private string type;
    private double rentalRate;
    private string insurancePolicyNumber;

    // Public properties allow controlled access to private fields
    public string VehicleNumber
    {
        get { return vehicleNumber; }
        set { vehicleNumber = value; }
    }

    public string Type
    {
        get { return type; }
        set { type = value; }
    }

    public double RentalRate
    {
        get { return rentalRate; }
        set { rentalRate = value; }
    }

    public string InsurancePolicyNumber
    {
        get { return insurancePolicyNumber; }
        set { insurancePolicyNumber = value; }
    }

    // Constructor initializes all vehicle-related data
    public Vehicle(string vehicleNumber, string type, double rentalRate, string insurancePolicyNumber)
    {
        this.vehicleNumber = vehicleNumber;
        this.type = type;
        this.rentalRate = rentalRate;
        this.insurancePolicyNumber = insurancePolicyNumber;
    }

    // Abstract method forces each vehicle type to define its own rental calculation logic
    public abstract int CalculateRentalCost(int days);

    // Common method to display insurance details
    public void GetInsuranceDetails()
    {
        Console.WriteLine($"insurance policy no.: {insurancePolicyNumber}");
    }
}


// Represents a Car in the rental system
class Car : Vehicle, IInsurable
{
    // Constructor passes vehicle details to base class
    public Car(string vehicleNumber, string type, double rentalRate, string insurancePolicyNumber)
        : base(vehicleNumber, type, rentalRate, insurancePolicyNumber) { }

    // Calculates rental cost for a car
    public override int CalculateRentalCost(int days)
    {
        return (int)RentalRate * days;
    }

    // Calculates insurance cost for a car
    public double CalculateInsurance(int days)
    {
        return 50 * days;
    }

    // Displays insurance information for the car
    public void GetInsuranceDetails()
    {
        Console.WriteLine($"insurance policy number is: {InsurancePolicyNumber}");
    }
}


// Represents a Bike in the rental system
class Bike : Vehicle, IInsurable
{
    // Constructor passes vehicle details to base class
    public Bike(string vehicleNumber, string type, double rentalRate, string insurancePolicyNumber)
        : base(vehicleNumber, type, rentalRate, insurancePolicyNumber) { }

    // Calculates rental cost for a bike
    public override int CalculateRentalCost(int days)
    {
        return (int)RentalRate * days;
    }

    // Calculates insurance cost for a bike
    public double CalculateInsurance(int days)
    {
        return 20 * days;
    }

    // Displays insurance information for the bike
    public void GetInsuranceDetails()
    {
        Console.WriteLine($"insurance policy number is: {InsurancePolicyNumber}");
    }
}


// Represents a Truck in the rental system
class Truck : Vehicle, IInsurable
{
    // Constructor passes vehicle details to base class
    public Truck(string vehicleNumber, string type, double rentalRate, string insurancePolicyNumber)
        : base(vehicleNumber, type, rentalRate, insurancePolicyNumber) { }

    // Calculates rental cost for a truck
    public override int CalculateRentalCost(int days)
    {
        return (int)RentalRate * days;
    }

    // Calculates insurance cost for a truck
    public double CalculateInsurance(int days)
    {
        return 100 * days;
    }

    // Displays insurance information for the truck
    public void GetInsuranceDetails()
    {
        Console.WriteLine($"insurance policy number is: {InsurancePolicyNumber}");
    }
}
