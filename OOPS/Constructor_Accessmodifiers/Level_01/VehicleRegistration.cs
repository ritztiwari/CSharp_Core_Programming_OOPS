using System;

public class VehicleRegistration
{
	//fields
	string ownerName;
	string vehivleType;

	//static registration fee common for all the registrations.
	static int registrationFee = 10000;

	// cons call.
	public VehicleRegistration(string ownerName,string vehicleType)
	{
		this.ownerName = ownerName;
		this.vehivleType = vehicleType;
	}

	// display vehicle details void return type.
	public void DisplayVehicleDetails()
	{
		Console.WriteLine($"owner name is: {ownerName} \nvehicle type is: {vehivleType}");
		Console.WriteLine($"registration fee is {registrationFee}");
	}

	//registration fee is updation method.
	public void UpdateRegistrationFee(int fee)
	{
		registrationFee = fee;
		Console.WriteLine($"updated registration fee is: {registrationFee}");
	}

}
