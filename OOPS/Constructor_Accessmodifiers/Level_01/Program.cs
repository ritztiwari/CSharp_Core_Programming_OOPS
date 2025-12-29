using System;

internal class Program 
{
    internal static void Main(string[] args)
    {
        //Book b = new Book("laws of human nature","robert greene",450);
        //b.DisplayBookDetails();

        //Circle c = new Circle(5.23);
        //c.DisplayCircleDetails();

        //Person p = new Person(150, 56);
        //Person k = new Person(p);
        //k.DisplayPersonDetails();

        //HotelBookingSystem h = new HotelBookingSystem("rishabh","single bed",4);
        //h.DisplayGuestDetails();

        //CarRentalSystem r = new CarRentalSystem();
        //r.TotalCost();

        //LibraryBookSystem l = new LibraryBookSystem("laws of human nature","robert greene",450,true);
        //l.GetBook();

        // object initialisation.
        //ProductInventory p = new ProductInventory("Dettol Handwash",150);

        // method calls to print details and total products.
        //p.DisplayProductDetails();
        //p.DisplayTotalProducts();

        // object initialisation.
        //OnlineCourseManagement o = new OnlineCourseManagement("B-Tech",4,160000);

        //display course details like coursename, duration etc.
        //o.DisplayCourseDetails();
        //institution update method.
        //o.UpdateInstituteName("GLA University");

        // object initialisation.
        //VehicleRegistration v = new VehicleRegistration("ramesh","car");

        //display course details like owner name, vehicle type etc.
        //v.DisplayVehicleDetails();
        //registration fee updation method call.
        //v.UpdateRegistrationFee(15000);

        //PostgraduateStudent u = new PostgraduateStudent(2215001446, "rishabh tiwari", 7.18,"B-Tech");
        //u.DisplayPostgraduateStudent();

        //EBook e = new EBook(22148233, "laws of human nature", "robert greene");
        //e.DisplayEbook();

        //BankAccountManagement b = new BankAccountManagement(554621644968864, "rishabh tiwari", 1524.36);
        //Console.WriteLine(b.GetBalance());
        //b.SetBalance(145265.32);
        //b.DisplayBankAccountManagement();

        //EmployeeRecord e = new EmployeeRecord(152424, "IT", 154320.03);
        //e.DisplayEmployeeRecord();

        Manager m = new Manager(152424, "IT", 154320.03);
        Console.WriteLine(m.GetEmployeeId());
        Console.WriteLine(m.GetDepartment());
        
    }
}



