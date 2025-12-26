using System;

public class Program
{
    internal static void Main(string[] args)
    {
        // taking an object employee as input.
        //Employee e = new Employee("rishabh", 154362, 25000);

        //display the objects properties.
        //e.DisplayDetails();

        // taking input of radius to calculate the area of cicle. 
        //Console.WriteLine("enter the radius:");
        //double.TryParse(Console.ReadLine() ?? "", out double value);

        // object declaration and calling.
        //AreaOfACircle a = new AreaOfACircle(value);
        //a.Area();

        Book b = new Book("Laws of Human Nature", "Robert Greene", 350);
        b.PrintDetails();
    }
}