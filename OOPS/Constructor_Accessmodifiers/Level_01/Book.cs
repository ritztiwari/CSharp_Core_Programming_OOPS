using System;

public class Book
{
    //fields 
    string title;
    string name;
    int price;

    //default constructor.
    public Book()
    {
        title = "";
        name = "";
        price = 0;
    }

    // parameterise constructor.
    public Book(string title,string name, int price)
    {
        this.title = title;
        this.name = name;
        this.price = price;
    }

    public void DisplayBookDetails()
    {
        Console.WriteLine($"book title: {title} \nauthor name: {name} \nbook price: {price}");
    }
}