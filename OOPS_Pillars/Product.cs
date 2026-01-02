//2.E - Commerce Platform
//Description: Develop a simplified e-commerce platform:
//● Create an abstract class Product with fields like productId, name, and price, and an
//abstract method CalculateDiscount().
//● Extend it into concrete classes: Electronics, Clothing, and Groceries.
//● Implement an interface ITaxable with methods CalculateTax() and GetTaxDetails() for
//applicable product categories.
//● Use encapsulation to protect product details, allowing updates only through setter
//methods.
//● Showcase polymorphism by creating a method that calculates and prints the final price
//(price + tax - discount) for a list of products.

// Interface that defines taxation-related behavior
// Any product that supports taxation must implement these methods
public interface ITaxable
{
    // Calculates tax amount for the product
    double CalculateTax();

    // Returns the tax rate applicable to the product
    double GetTaxDetails();
}


// Abstract base class representing a general product
public abstract class Product
{
    // Private fields protect product identity data (Encapsulation)
    private string productId;
    private string name;

    // Internal field accessible within the same assembly
    internal double price;

    private double tax;

    // Public properties provide controlled access to product data
    public string ProductId
    {
        get { return productId; }
        set { productId = value; }
    }

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    // Constructor initializes product information
    public Product(string productId, string name, double price)
    {
        this.productId = productId;
        this.name = name;
        this.price = price;
    }

    // Abstract method forces each product type to define its own discount logic
    public abstract double CalculateDiscount();
}


// Represents electronic products in the store
class Electronics : Product, ITaxable
{
    // Discount percentage specific to electronics
    private double discountPercent;

    // Constructor initializes product and discount information
    public Electronics(string productId, string name, double price, double discount)
        : base(productId, name, price)
    {
        this.discountPercent = discount;
    }

    // Calculates discount after adding applicable tax
    public override double CalculateDiscount()
    {
        return (price + CalculateTax()) * discountPercent / 100;
    }

    // Calculates tax amount for electronics
    public double CalculateTax()
    {
        return Price * GetTaxDetails();
    }

    // Returns tax rate for electronics (18%)
    public double GetTaxDetails()
    {
        return 0.18;
    }
}


// Represents clothing products in the store
class Clothing : Product, ITaxable
{
    // Discount percentage specific to clothing
    private double discountPercent;

    // Constructor initializes product and discount information
    public Clothing(string productId, string name, double price, double discount)
        : base(productId, name, price)
    {
        this.discountPercent = discount;
    }

    // Calculates discount after adding applicable tax
    public override double CalculateDiscount()
    {
        return (price + CalculateTax()) * discountPercent / 100;
    }

    // Calculates tax amount for clothing
    public double CalculateTax()
    {
        return Price * GetTaxDetails();
    }

    // Returns tax rate for clothing (12%)
    public double GetTaxDetails()
    {
        return 0.12;
    }
}


// Represents grocery products in the store
class Groceries : Product, ITaxable
{
    // Discount percentage specific to groceries
    private double discountPercent;

    // Constructor initializes product and discount information
    public Groceries(string productId, string name, double price, double discount)
        : base(productId, name, price)
    {
        this.discountPercent = discount;
    }

    // Calculates discount after adding applicable tax
    public override double CalculateDiscount()
    {
        return (price + CalculateTax()) * discountPercent / 100;
    }

    // Calculates tax amount for groceries
    public double CalculateTax()
    {
        return Price * GetTaxDetails();
    }

    // Returns tax rate for groceries (5%)
    public double GetTaxDetails()
    {
        return 0.05;
    }
}
