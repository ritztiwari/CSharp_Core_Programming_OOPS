using System;

internal class VehicleRegistrationSystem
{
    //fields
    internal static double registrationFee = 1500;
    internal string ownerName;
    internal string vehicleType;
    internal readonly string registrationNumber;

    //parameterised constructors call
    public VehicleRegistrationSystem(string ownerName, string vehicleType, string registrationNumber)
    {
        this.ownerName = ownerName;
        this.vehicleType = vehicleType;
        this.registrationNumber = registrationNumber;
    }

    //static methods to update registration fee
    public static void UpdateRegistrationFee(double newRegistrationFee)
    {
        registrationFee = newRegistrationFee;
        Console.WriteLine($"new registration fee is: {registrationFee}");
    }

    //displaying resutls.
    public void DisplayVehicleRegistrationSystemDetails()
    {
        Console.WriteLine($"owner name is: {ownerName} \nvehicle type is: {vehicleType} \nregistration number is: {registrationNumber}");
    }
}