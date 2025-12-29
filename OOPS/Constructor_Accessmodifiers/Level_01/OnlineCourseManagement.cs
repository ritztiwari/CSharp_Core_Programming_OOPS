using System;

public class OnlineCourseManagement 
{
    string courseName;
    int duration;
    int fee;

    static string institutionName = "IIT Delhi";

    public OnlineCourseManagement(string courseName,int duration, int fee)
    {
        this.courseName = courseName;
        this.duration = duration;
        this.fee = fee;
    }
    
    public void DisplayCourseDetails()
    {
        Console.WriteLine($"course is:{courseName} \ncourse duration in years:{duration} \ncourse fee is:{fee}");
        Console.WriteLine($"institution name is {institutionName}");
    }

    public void UpdateInstituteName(string institutionName)
    {
        institutionName = institutionName;
        Console.WriteLine( institutionName);
    }
}
