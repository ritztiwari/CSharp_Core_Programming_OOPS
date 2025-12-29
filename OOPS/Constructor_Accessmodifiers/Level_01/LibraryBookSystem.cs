using System;

public class LibraryBookSystem
{
	//fields 
	string title;
	string authorName;
	int price;
	bool availability;

	//default constructor.
	public LibraryBookSystem()
	{
		title = "";
		authorName = "";
		price = 0;
		availability = false;
	}

	// parameterise constructor.
	public LibraryBookSystem(string title, string name, int price,bool availability)
	{
		this.title = title;
		this.authorName = name;
		this.price = price;
		this.availability = availability;
	}

	public void GetBook()
	{
		if (availability != false)
		{
			Console.WriteLine("book is available");
		}
		else
		{
			Console.WriteLine("book is not available");
		}
	}
}