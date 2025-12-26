using System;

internal class Book
{
    private string title;
    private string authorName;
    private int price;

    internal Book(string title, string authorName, int price)
    {
        this.title = title; 
        this.authorName = authorName;
        this.price = price;
    }

    internal void PrintDetails()
    {
        Console.WriteLine($"title is {title} Author name is {authorName} and the price of the book is Rs.{price}");
    }
}