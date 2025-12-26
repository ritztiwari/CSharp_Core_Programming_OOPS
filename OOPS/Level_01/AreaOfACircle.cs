using System;

internal class AreaOfACircle
{
    // radius attribute
    private double radius;

    // construtor to assign radius value
    internal AreaOfACircle(double radius)
    {
        this.radius = radius;
    }

    // methods to calculate area of circle.
    internal void Area()
    {
        double area = Math.PI * radius * radius;      

        Console.WriteLine(area); 
    }
}