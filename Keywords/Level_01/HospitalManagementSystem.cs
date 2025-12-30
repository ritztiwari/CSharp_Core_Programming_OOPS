using System;

internal class HospitalManagementSystem
{
    //fields
    internal static string hospitalName = "yasodha hospital";
    internal static int totalPatients;
    internal string name;
    internal int age;
    internal string alinment;
    internal readonly string patientId;

    //parameterised constructor call
    public HospitalManagementSystem(string name, int age, string alinment,string patientId)
    {
        this.name = name;
        this.age = age;
        this.alinment = alinment;
        this.patientId = patientId;
        totalPatients++;
    }

    //static methods call to get total patients
    public static void GetTotalPatients()
    {
        Console.WriteLine($"total number of patients is: {totalPatients}");
    }


    //display results
    public void DisplayHospitalManagementSystemDetails()
    {
        Console.WriteLine($"name is: {name} \nage is: {age} \nalinment is: {alinment} \npatient id is: {patientId} \nadmitted to: {hospitalName}");
    }
}