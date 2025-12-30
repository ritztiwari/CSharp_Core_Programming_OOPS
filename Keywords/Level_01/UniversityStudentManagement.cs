using System;

internal class UniversityStudentManagement
{
    //fields
    internal static string universityName = "GLA Universiyty";
    internal static int totalStudents;
    internal string name;
    internal readonly long rollNumber;
    internal double grade;

    //parameterised constructor call
    public UniversityStudentManagement(string  name, long rollNumber, double grade)
    {
        this.name = name;
        this.rollNumber = rollNumber;
        this.grade = grade;
        totalStudents++;
    }

    //static method to display total students
    public static void DisplayTotalStudents()
    {
        Console.WriteLine($"total number of students in the universoty is: {totalStudents}");
    }


    // displaying resutls
    public void DisplayUniversityStudentManagementDetails()
    {
        Console.WriteLine($"student name is: {name} \nuniversity roll number is: {rollNumber} \ngrade obtained by student: {grade} \n{name} is studnet of {universityName}\n");
    }

}