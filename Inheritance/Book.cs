class Book
{
    internal string title;
    internal int publicationYear;

    public Book(string title, int publicationYear)
    {
        this.title = title;
        this.publicationYear = publicationYear;
    }
}

class Author : Book
{
    internal string name;
    internal string bio;

    public Author(string title,int publicationYear,string name,string bio) : base(title, publicationYear)
    {
        this.name = name;
        this.bio = bio;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"author name is: {name}\nand bio is: {bio}\ntitle is:{title}\npublication year is:{publicationYear}");
    }
}