using System;
using System.Runtime.InteropServices;

internal class Program
{
    internal static void Main(string[] args)
    {
        //Customer customer1 = new Customer("rishabh");
        //Bank bank1 = new Bank("SBI");
        //bank1.OpenAccount(c, 1000);
        //customer1.ViewBalance();


        //Book book1 = new Book("laws of human nature", "robert greene");
        //Book book2 = new Book("think like a monk", "jay shetty");

        //Library library1 = new Library("Central Library");
        //Library library2 = new Library("City Library");
        //library1.AddBook(book1);
        //library1.AddBook(book2);
        //library2.AddBook(book1);

        //library1.DisplayBooks();
        //library2.DisplayBooks();

        //Company company = new Company("Tech Solutions");
        //company.AddDepartment("HR");
        //company.AddDepartment("IT");
        //company.DisplayCompanyDetails();

        //Hospital hospital = new Hospital("City Hospital");
        //Doctor doctor = new Doctor("Rahul");
        //Doctor doctor1 = new Doctor("Smith");
        //Patient patient = new Patient("Anay");

        //hospital.AddDoctor(doctor);
        //hospital.AddPatient(patient);

        //doctor.AddPatient(patient);
        //doctor1.AddPatient(patient);
        //doctor.Consult(patient);
        //doctor.ShowPatients();
        //patient.ShowDoctors();

        //Product p1 = new Product("Laptop", 1200.0);
        //Product p2 = new Product("Smartphone", 800.0);
        //Product p3 = new Product("Tablet", 5000.0);

        //Customerr c = new Customerr("Alice");
        //Order order = new Order(101);

        //order.AddProduct(p1);
        //order.AddProduct(p2);
        //order.AddProduct(p3);

        //c.PlaceOrder(order);

        //Console.WriteLine($"Total Bill Amount: {order.CalculateTotal()}");

        //School school = new School("jkg international school");
        //Student student1 = new Student("rishabh");
        //Student student2 = new Student("uday");
        //school.AddStudent(student1);
        //school.AddStudent(student2);

        //Course course1 = new Course("Mathematics");
        //Course course2 = new Course("Science");
        //student1.AddCourse(course1);
        //student1.AddCourse(course2);
        //student2.AddCourse(course1);

        //course1.ShowEnrolledStudents();
        //course2.ShowEnrolledStudents();
        //student1.ViewEnrolledCourses();
        //school.ShowStudents();

        // Demonstration of Composition and Aggregation Relationship
        University university = new University("Global University");
        university.AddDepartment("Computer Science");
        university.AddDepartment("Business Administration");

        Faculty fac1 = new Faculty("Dr. Manish Gpyal");
        Faculty fac2 = new Faculty("Prof. Anup Goyal");
        university.AddFaculty(fac1);
        university.AddFaculty(fac2);

        university.DisplayDetails();

    }
}