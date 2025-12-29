using System;

public class BookLibrarySystem
{
    public int ISBN;
    protected string title;
    private string author;

    public BookLibrarySystem(int ISBN,string title,string author)
    {
        this.ISBN = ISBN;
        this.title = title;
        this.author = author;
    }

    public string GetAuthor()
    {
        return author;
    }

    public void SetAuthor(string author)
    {
         this.author = author;
    }
}

class EBook : BookLibrarySystem
{
    public EBook(int ISBN,string title,string author) : base(ISBN, title, author)
    {
    }

    public void DisplayEbook()
    {
        Console.WriteLine($"ISBN number is: {ISBN}");
        Console.WriteLine($"title is: {title}");
        Console.WriteLine($"author name is: {GetAuthor()}");
    }
}