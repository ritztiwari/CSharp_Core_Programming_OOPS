using System;

internal class LibraryManagementSystem
{
    //fields
    public static string libraryName = "Central Library";
    public string title;
    public readonly string ISBN;
    public string author;

    //parameterised constructor call
    public LibraryManagementSystem(string title,string ISBN,string author)
    {
        this.title = title;
        this.ISBN = ISBN;
        this.author = author;
    }

    //display library name.
    public void DisplayLibraryName()
    {
        Console.WriteLine($"library name is: {libraryName}");
    }

    //display output
    public void DisplayLibraryManagementSystemDetails()
    {
        Console.WriteLine($"title is: {title} \nauthor name is: {author} \nunique book identification number is: {ISBN}\n");
    }
}