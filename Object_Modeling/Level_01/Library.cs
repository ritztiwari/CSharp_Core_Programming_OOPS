using System.Text;

class Library
{
    public string library;
    public List<Book> Books;

    public Library(string library)
    {
        this.library = library;
        Books = new List<Book>();
    }

    public void AddBook(Book book)
    {
        Books.Add(book);
    }

    public void DisplayBooks()
    {
        Console.WriteLine($"library name is: {library}");
        foreach(var book in Books)
        {
            Console.WriteLine(book);
        }
        Console.WriteLine();
    }

}

class Book
{
    public string title;
    public string author;

    public Book(string title,string author)
    {
        this.title = title; 
        this.author = author;
    }

    public override string ToString()
    {
        return $"{title} - {author}";
    } 

}