using System;

public class CarRentalSystem
{
    string customerName;
    string carModel;
    int rentalDays;
    int rentPerDay = 300;

    public CarRentalSystem()
    {
        this.customerName = "Guest";
        this.carModel = string.Empty;
        this.rentalDays = 0;
    }

    public CarRentalSystem(string customerName, string carModel, int rentalDays)
    {
        this.customerName = customerName;   
        this.carModel = carModel;
        this.rentalDays = rentalDays;
    }

    public void UpdateRentPerDay(int rent)
    {
        this.rentPerDay = rent;
    }

    public void TotalCost()
    {
        int totalCost = rentPerDay * rentalDays;
        Console.WriteLine($"total cost is: {totalCost}");
    }
}