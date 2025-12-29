using System;

public class ProductInventory
{
    // fields productname, price.
    string ProductName;
    int price;

    // static variable belongs to the class.
    static int TotalProduct = 0;

    //Constructor call to initialise the Object
    public ProductInventory(string ProductName, int price)
    {
        this.ProductName = ProductName;     
        this.price = price;
        TotalProduct++;
    }
    
    //display product details.
    public void DisplayProductDetails()
    {
        Console.WriteLine($"{ProductName}\n{price}");
    }

    //print total no. of products.
    public void DisplayTotalProducts()
    {
        Console.WriteLine($"\nTotal no. of Products are:{TotalProduct}");
    }
}