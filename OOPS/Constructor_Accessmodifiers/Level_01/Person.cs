using System;

public class Person
{
    //attribute
    double height;
    double weight;

    //parameterised constructor
    public Person(double height, double weight)
    {
        this.height = height;
        this.weight = weight;
    }

    //default constructor
    public Person(Person p)
    {
        this.height = p.height;
        this.weight = p.weight; 
    }

    // display method
    public void DisplayPersonDetails()
    {
        Console.WriteLine($"person height is: {height} \nperson weight is: {weight}");
    }
}