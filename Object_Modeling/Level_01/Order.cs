public class Order
{
    public int OrderID;
    public List<Product> Products;
    public Order(int orderId)
    {
        OrderID = orderId;
        Products = new List<Product>();
    }
    public void AddProduct(Product product)
    {
        Products.Add(product);
    }
    // method to calculate total price of the order
    public double CalculateTotal()
    {
        double total = 0;
        foreach (var product in Products)
        {
            total += product.Price;
        }
        return total;
    }
}
// Product class
public class Product
{
    public string Name;
    public double Price;
    public Product(string name, double price)
    {
        Name = name;
        Price = price;
    }
}
// Customer class
public class Customerr
{
    public string Name;
    public List<Order> Orders;

    public Customerr(string name)
    {
        Name = name;
        Orders = new List<Order>();
    }

    // Communication method
    public void PlaceOrder(Order order)
    {
        Orders.Add(order);
        Console.WriteLine($"{Name} placed Order ID: {order.OrderID}");
    }
}
