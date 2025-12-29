using System;

public class UniversityManagementSystem
{
	public uint rollNumber;
	protected string name;
	private double CGPA;

	public UniversityManagementSystem(uint rollNumber, string name, double CGPA)
	{
		this.rollNumber = rollNumber;
		this.name = name;
		this.CGPA = CGPA;
	}

	public double GetCGPA()
	{
		return CGPA;
	}

	public void SetCGPA(double CGPA)
	{
		if (CGPA >= 0 && CGPA <= 10)
		{
			this.CGPA = CGPA;
		}
		else
		{
			Console.WriteLine("invalid CGPA");
		}

	}

	public void Display()
	{
		Console.WriteLine($"roll number is: {rollNumber}");
		Console.WriteLine($"name is: {name}");
		Console.WriteLine($"CGPA is: {CGPA}");
	}

}


class PostgraduateStudent : UniversityManagementSystem
{
	private string specialisation;

	public PostgraduateStudent(uint rollNumber, string name, double CGPA, string specialisation) : base(rollNumber, name, CGPA)
	{
		this.specialisation = specialisation;
	}

	public void DisplayPostgraduateStudent()
	{
		Console.WriteLine($"roll number is: {rollNumber}");
		Console.WriteLine($"name is: {name}");
		Console.WriteLine($"CGPA is: {GetCGPA()}");
		Console.WriteLine($"specialisation is: {specialisation}");
	}
}

