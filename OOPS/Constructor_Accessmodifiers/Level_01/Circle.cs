using System;

public class Circle 
{
	double radius;

	public Circle(double radius)
	{
		this.radius = radius;
	}

	public Circle()
	{
		this.radius = 0;
	}

	public void DisplayCircleDetails() 
	{
		Console.WriteLine($"radius is: {radius}");
	}
}