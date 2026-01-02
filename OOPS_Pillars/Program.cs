using System;
using System.Net.Http.Headers;
using System.Security.Cryptography;

internal class Program
{
    internal static void Main(string[] args)
    {
        //List<Employee> employees = new List<Employee>();

        //Employee e1 = new FullTimeEmployee(101, "Rishabh", 50000);
        //Employee e2 = new PartTimeEmployee(102, "Amit", 80, 300);

        //e1.AssignDepartment("IT");
        //e2.AssignDepartment("HR");

        //employees.Add(e1);
        //employees.Add(e2);

        //foreach (Employee emp in employees)
        //{
        //    emp.DisplayDetails();
        //}

        //Product laptop = new Electronics("101", "Laptop", 60000, 18);

        //Product shirt = new Clothing("102", "Shirt", 2000, 12);

        //Product rice = new Groceries("103", "Rice Bag", 1500, 5);

        //List<Product> products = new List<Product> { laptop,shirt,rice};

        //foreach (Product p in products)
        //{
        //    double discount = p.CalculateDiscount();

        //    Console.WriteLine($"product id: {p.ProductId}");
        //    Console.WriteLine($"Product: {p.Name}");
        //    Console.WriteLine($"Base Price: {p.Price:F2}");
        //    Console.WriteLine($"Discount: {discount:F2}");
        //    Console.WriteLine($"final prices: {p.Price - discount:F2}\n");
        //}


        //List<Vehicle> vehicles = new List<Vehicle>
        //{
        //    new Car("UP32CB1234","patrol" ,2000, "CAR-991"),
        //    new Bike("UP14BC4567","patrol",500, "BIKE-221"),
        //    new Truck("UP16KB8901","diesel",5000, "TRUCK-881")
        //};

        //int days = 5;

        //foreach (Vehicle v in vehicles)
        //{
        //    double rental = v.CalculateRentalCost(days);
        //    double insurance = v is IInsurable ins ? ins.CalculateInsurance(days) : 0;

        //    Console.WriteLine($"Vehicle Type: {v.Type} | Vehicle Number: {v.VehicleNumber}");
        //    Console.WriteLine($"Rental Cost: {rental}");
        //    Console.WriteLine($"Insurance Cost: {insurance}");

        //    Console.WriteLine($"Total Payable: {rental + insurance}\n");
        //}

        //List<BankAccount> accounts = new List<BankAccount>();

        //accounts.Add(new SavingsAccount("101", "rishabh", 80000));
        //accounts.Add(new CurrentAccount("102", "uday", 150000));
        //accounts.Add(new CurrentAccount("103", "amit", 15000));

        //foreach (BankAccount acc in accounts)
        //{
        //    Console.WriteLine("--------------------------------");
        //    acc.Display();
        //    double interest = acc.CalculateInterest();
        //    Console.WriteLine($"Interest: {interest}");

        //    if (acc is ILoanable loanAcc)
        //    {
        //        loanAcc.ApplyForLoan(50000);
        //        Console.WriteLine($"Loan Eligible: {loanAcc.CalculateLoanEligibility()}");
        //    }
        //}

        //List<FoodItem> foods = new List<FoodItem>();

        //foods.Add(new VegItem("paneer", 150, 50));
        //foods.Add(new NonVegItem("chicken tikka", 150, 50));

        //foreach (FoodItem fd in foods)
        //{
        //    fd.GetItemDetails();
        //    fd.CalculateTotalPrice();
        //    Console.WriteLine();
        //}

        List<Patient> patients = new List<Patient>();

        patients.Add(new InPatient(1, "Ravi", 30, 5, 2000));
        patients.Add(new OutPatient(2, "Amit", 25, 500));

        foreach (Patient p in patients)
        {
            p.GetPatientDetails();
            Console.WriteLine($"Bill Amount: {p.CalculateBill()}");

            if (p is IMedicalRecord record)
            {
                record.AddRecord("Routine Checkup");
                record.AddRecord("Prescribed Medicine");
                record.ViewRecords();
            }

            Console.WriteLine();
        }

        //List<Vehicles> fleet = new List<Vehicles>
        //{
        //    new Cars("1", "Ravi", 15),
        //    new Bikes("2", "Amit", 10),
        //    new Auto("3", "Suresh", 12)
        //};

        //double distance = 10;

        //foreach (Vehicles v in fleet)
        //{
        //    v.GetVehicleDetails();
        //    Console.WriteLine($"Fare for {distance} km: {v.CalculateFare(distance)}");

        //    if (v is IGPS gps)
        //    {
        //        gps.UpdateLocation("ghaziabad");
        //        Console.WriteLine($"Current Location: {gps.GetCurrentLocation()}");
        //    }

        //    Console.WriteLine();
        //}

        //List<LibraryItem> items = new List<LibraryItem>
        //{
        //    new Book(1, "C# Fundamentals", "MS Press"),
        //    new Magazine(2, "lwas of human nature", "robert greene"),
        //    new DVD(3, "think like a monk", "jay shetty")
        //};

        //foreach (LibraryItem item in items)
        //{
        //    item.GetItemDetails();
        //    Console.WriteLine($"Loan Duration: {item.GetLoanDuration()} days");

        //    if (item is IReservable reservable)
        //    {
        //        Console.WriteLine($"Available: {reservable.CheckAvailability()}");
        //        reservable.ReserveItem("Rishabh");
        //        Console.WriteLine($"Available After Reservation: {reservable.CheckAvailability()}");
        //    }

        //    Console.WriteLine();
        //}
    }
}