//7.Hospital Patient Management
//Description: Design a system to manage patients in a hospital.
//● Abstract Class:
//o Create an abstract class Patient with fields: patientId, name, and age.
//o Add an abstract method CalculateBill().
//o Implement a concrete method GetPatientDetails().
//● Subclasses:
//o Extend Patient into InPatient and OutPatient.
//o Implement CalculateBill() differently for each subclass.
//● Interface:
//o Implement an interface IMedicalRecord.
//o Define methods AddRecord() and ViewRecords().
//● Encapsulation:
//o Protect sensitive patient data like diagnosis and medical history.
//● Polymorphism:
//o Use a Patient reference to handle different patient types dynamically.
//o Display billing details based on polymorphic behavior.

// Interface that defines how medical records should be handled
// Any patient type that maintains records must implement these methods
interface IMedicalRecord
{
    // Adds a new entry to the patient's medical history
    void AddRecord(string record);

    // Displays all stored medical records of the patient
    void ViewRecords();
}


// Abstract base class that represents a general patient in the hospital
public abstract class Patient
{
    // Private fields protect core patient data (Encapsulation)
    private int patientId;
    private string name;
    private int age;

    // Protected fields accessible to derived classes only
    protected string diagnosis;
    protected List<string> medicalHistory = new List<string>();

    // Constructor initializes patient identity details
    public Patient(int patientId, string name, int age)
    {
        this.patientId = patientId;
        this.name = name;
        this.age = age;
    }

    // Public properties provide controlled access to patient data
    public int PatientId
    {
        get { return patientId; }
        set { patientId = value; }
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Age
    {
        get { return age; }
        set { age = value; }
    }

    // Abstract method forces each patient type to define its own billing logic
    public abstract double CalculateBill();

    // Concrete method common to all patient types
    public void GetPatientDetails()
    {
        Console.WriteLine($"patient id: {patientId}");
        Console.WriteLine($"name is: {name}");
        Console.WriteLine($"age is: {age}");
    }
}


// Represents a patient who stays in the hospital for treatment
class InPatient : Patient, IMedicalRecord
{
    // Additional details specific to in-patients
    private int daysAdmitted;
    private double dailyCharge;

    // Constructor initializes both patient details and in-patient data
    public InPatient(int id, string name, int age, int days, double charge)
        : base(id, name, age)
    {
        daysAdmitted = days;
        dailyCharge = charge;
    }

    // Calculates bill based on number of days admitted
    public override double CalculateBill()
    {
        return daysAdmitted * dailyCharge;
    }

    // Adds a new medical record entry
    public void AddRecord(string record)
    {
        medicalHistory.Add(record);
    }

    // Displays complete medical history
    public void ViewRecords()
    {
        Console.WriteLine("Medical Records:");
        foreach (var r in medicalHistory)
            Console.WriteLine(r);
    }
}


// Represents a patient who visits for consultation only
class OutPatient : Patient, IMedicalRecord
{
    // Consultation fee specific to out-patient
    private double consultationFee;

    // Constructor initializes patient and consultation details
    public OutPatient(int id, string name, int age, double fee)
        : base(id, name, age)
    {
        consultationFee = fee;
    }

    // Calculates bill based on consultation fee
    public override double CalculateBill()
    {
        return consultationFee;
    }

    // Adds a new medical record entry
    public void AddRecord(string record)
    {
        medicalHistory.Add(record);
    }

    // Displays complete medical history
    public void ViewRecords()
    {
        Console.WriteLine("Medical Records:");
        foreach (var r in medicalHistory)
            Console.WriteLine(r);
    }
}

