//5.Library Management System
//Description: Develop a library management system:
//● Use an abstract class LibraryItem with fields like itemId, title, and author.
//● Add an abstract method GetLoanDuration() and a concrete method GetItemDetails().
//● Create subclasses Book, Magazine, and DVD, overriding GetLoanDuration() with
//specific logic.
//● Implement an interface IReservable with methods ReserveItem() and
//CheckAvailability().
//● Apply encapsulation to secure details like the borrower’s personal data.
//● Use polymorphism to allow a general LibraryItem reference to manage all items.


// Interface that defines reservation-related operations
interface IReservable
{
    // Method to reserve an item for a borrower
    void ReserveItem(string borrowerName);

    // Method to check if the item is currently available
    bool CheckAvailability();
}


// Abstract base class representing a generic library item
public abstract class LibraryItem
{
    // Private fields to protect item details (Encapsulation)
    private int itemId;
    private string title;
    private string author;

    // Private fields for borrower data (secured information)
    private string borrowerName;
    private bool isAvailable = true;

    // Constructor initializes basic item information
    public LibraryItem(int itemId, string title, string author)
    {
        this.itemId = itemId;
        this.title = title;
        this.author = author;
    }

    // Protected property to allow derived classes to access availability safely
    protected bool IsAvailable
    {
        get { return isAvailable; }
        set { isAvailable = value; }
    }

    // Protected property to allow derived classes to store borrower name
    protected string BorrowerName
    {
        get { return borrowerName; }
        set { borrowerName = value; }
    }

    // Public properties provide controlled access to item details
    public int ItemId
    {
        get { return itemId; }
        set { itemId = value; }
    }

    public string Title
    {
        get { return title; }
        set { title = value; }
    }

    public string Author
    {
        get { return author; }
        set { author = value; }
    }

    // Abstract method forces subclasses to define their own loan duration
    public abstract int GetLoanDuration();

    // Concrete method shared by all library items
    public void GetItemDetails()
    {
        Console.WriteLine($"Item id: {itemId}");
        Console.WriteLine($"title is: {title}");
        Console.WriteLine($"author is: {author}");
    }
}


// Book class represents a specific type of library item
public class Book : LibraryItem, IReservable
{
    // Constructor passes data to base class
    public Book(int id, string title, string author)
        : base(id, title, author) { }

    // Books can be borrowed for 14 days
    public override int GetLoanDuration()
    {
        return 14; // 2 weeks
    }

    // Reserve the book if it is available
    public void ReserveItem(string borrowerName)
    {
        if (IsAvailable)
        {
            BorrowerName = borrowerName;
            IsAvailable = false;
            Console.WriteLine("Book reserved successfully.");
        }
        else
        {
            Console.WriteLine("Book is currently unavailable.");
        }
    }

    // Check whether the book is free to borrow
    public bool CheckAvailability()
    {
        return IsAvailable;
    }
}


// Magazine class represents another type of library item
public class Magazine : LibraryItem, IReservable
{
    // Constructor forwards parameters to base class
    public Magazine(int id, string title, string author)
        : base(id, title, author) { }

    // Magazines can be borrowed for 7 days
    public override int GetLoanDuration()
    {
        return 7; // 1 week
    }

    // Reserve the magazine if available
    public void ReserveItem(string borrowerName)
    {
        if (IsAvailable)
        {
            BorrowerName = borrowerName;
            IsAvailable = false;
            Console.WriteLine("Magazine reserved successfully.");
        }
        else
        {
            Console.WriteLine("Magazine is currently unavailable.");
        }
    }

    // Check magazine availability
    public bool CheckAvailability()
    {
        return IsAvailable;
    }
}


// DVD class represents digital media in the library
public class DVD : LibraryItem, IReservable
{
    // Constructor initializes DVD details
    public DVD(int id, string title, string author)
        : base(id, title, author) { }

    // DVDs have a shorter loan duration
    public override int GetLoanDuration()
    {
        return 3; // 3 days
    }

    // Reserve the DVD if not already borrowed
    public void ReserveItem(string borrowerName)
    {
        if (IsAvailable)
        {
            BorrowerName = borrowerName;
            IsAvailable = false;
            Console.WriteLine("DVD reserved successfully.");
        }
        else
        {
            Console.WriteLine("DVD is currently unavailable.");
        }
    }

    // Check DVD availability
    public bool CheckAvailability()
    {
        return IsAvailable;
    }
}
