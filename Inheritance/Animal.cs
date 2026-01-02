using System;

class Animal
{
    internal string name;
    internal int age;

    public virtual void Sound() // Mark as virtual to allow overriding
    {
        Console.WriteLine("Animal makes a sound");
    }
}

class Dog : Animal
{
    public override void Sound() // Override the base class method
    {
        Console.WriteLine("Dog barks");
    }
}

class Cat : Animal
{
    public override void Sound() // Override the base class method
    {
        Console.WriteLine("Cat meows");
    }
}

class Bird : Animal
{
    public override void Sound() // Override the base class method
    {
        Console.WriteLine("Bird Chirps");
    }
}