using System;

public class HotelBookingSystem
{
    //attributes
    string guestName;
    string roomType;
    int nights;

    //default constructor
    public HotelBookingSystem()
    {
        this.guestName = "guest";
        this.roomType = "single";
        this.nights = 1;
    }

    // parameterised constructor
    public HotelBookingSystem(string guestName, string roomType, int nights)
    {
        this.guestName = guestName;
        this.roomType= roomType;
        this.nights = nights;
    }

    //copy constructor
    public HotelBookingSystem(HotelBookingSystem h)
    {
        this.guestName = h.guestName;
        this.roomType = h.roomType;
        this.nights = h.nights;
    }

    public void DisplayGuestDetails()
    {
        Console.WriteLine($"guest name is: {guestName} \nroom type is: {roomType} \nno. of nights in hotel is: {nights}");
    }
        
}