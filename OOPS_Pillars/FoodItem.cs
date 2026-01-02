//6.Online Food Delivery System
//Description: Create an online food delivery system:
//● Define an abstract class FoodItem with fields like itemName, price, and quantity.

//● Add abstract methods CalculateTotalPrice() and concrete methods like
//GetItemDetails().
//● Extend it into classes VegItem and NonVegItem, overriding CalculateTotalPrice() to
//include additional charges.
//● Use an interface IDiscountable with methods ApplyDiscount() and GetDiscountDetails().
//● Use polymorphism to handle different types of food items dynamically.

// Interface that defines discount-related behavior
// Any food item offering discounts must implement these methods
public interface IDiscountable
{
    // Applies discount based on the given percentage
    void ApplyDiscount(double percentage);

    // Displays discount-related item information
    void GetDiscountDetails();
}


// Abstract class representing a generic food item
public abstract class FoodItem
{
    // Private fields protect food item data (Encapsulation)
    private string itemName;
    private double price;
    private int quantity;

    // Constructor initializes item details
    public FoodItem(string itemName, double price, int quantity)
    {
        this.itemName = itemName;
        this.price = price;
        this.quantity = quantity;
    }

    // Public properties allow controlled access to item data
    public string ItemName
    {
        get { return itemName; }
        set { itemName = value; }
    }

    public double Price
    {
        get { return price; }
        set { price = value; }
    }

    public int Quantity
    {
        get { return quantity; }
        set { quantity = value; }
    }

    // Abstract method forces each food type to define its own pricing logic
    public abstract void CalculateTotalPrice();

    // Common method to display basic item details
    public void GetItemDetails()
    {
        Console.WriteLine($"item name: {itemName}");
        Console.WriteLine($"price :{price}");
        Console.WriteLine($"quantity: {quantity}");
    }
}


// Represents vegetarian food items
class VegItem : FoodItem, IDiscountable
{
    // Additional service charge for veg items
    private double serviceCharge = 150;

    // Constructor initializes item data
    public VegItem(string itemName, double price, int quantity)
        : base(itemName, price, quantity) { }

    // Calculates total price including service charge
    public override void CalculateTotalPrice()
    {
        double totalPrice = Price * Quantity + serviceCharge;
        Console.WriteLine($"total price is: {totalPrice}");
    }

    // Calculates and displays discount amount
    public void ApplyDiscount(double percentage)
    {
        double totalPriceAfterDiscount = (Price + serviceCharge) * percentage / 100;
        Console.Write($"discount is: {totalPriceAfterDiscount}");
    }

    // Displays item and pricing details related to discount
    public void GetDiscountDetails()
    {
        base.GetItemDetails();
        Console.WriteLine($"total price: {Price + serviceCharge}");
    }
}


// Represents non-vegetarian food items
class NonVegItem : FoodItem, IDiscountable
{
    // Additional service charge for non-veg items
    private double serviceCharge = 200;

    // Constructor initializes item data
    public NonVegItem(string itemName, double price, int quantity)
        : base(itemName, price, quantity) { }

    // Calculates total price including service charge
    public override void CalculateTotalPrice()
    {
        double totalPrice = Price * Quantity + serviceCharge;
        Console.WriteLine($"total price is: {totalPrice}");
    }

    // Calculates and displays discount amount
    public void ApplyDiscount(double percentage)
    {
        double totalPriceAfterDiscount = (Price * Quantity + serviceCharge) * percentage / 100;
        Console.Write($"discount is: {totalPriceAfterDiscount}");
    }

    // Displays item and pricing details related to discount
    public void GetDiscountDetails()
    {
        base.GetItemDetails();
        Console.WriteLine($"total price: {Price * Quantity + serviceCharge}");
    }
}
