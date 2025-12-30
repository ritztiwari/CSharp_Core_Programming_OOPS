using System;

internal class ShoppingCartSystem
{
    //fields
    public static double discount = 10;
    public string productName;
    public double price;
    public int quantity;
    public readonly string productId;


    //parameterised constructor call
    public ShoppingCartSystem(string productName, double price, int quantity, string productId)
    {
        this.productName = productName;
        this.price = price;
        this.quantity = quantity;
        this.productId = productId;
    }

    //static method to Update Discount.
    public static void UpdateDiscount(double newDiscount)
    {
        discount = newDiscount;
        Console.WriteLine($"new discount is: {discount}");
    }

    // display output
    public void DisplayShoppingCartSystemDetails()
    {
        Console.WriteLine($"product name is: {productName} \nprice is: Rs {price} \nquantity of product is: {quantity} \nproduct id is: {productId}");
    }

}