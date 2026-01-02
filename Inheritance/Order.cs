class Order
{
    internal int orderId;
    internal string date;
    
    public Order(int orderId, string date)
    {
        this.orderId = orderId;
        this.date = date;
    }
}

class ShippedOrder : Order
{
    internal int trackingId;

    public ShippedOrder(int orderId, string date, int trackingId) : base(orderId, date)
    {
        this.trackingId = trackingId;
    }

    public virtual void GetOrderStatus()
    {
        Console.WriteLine($"order id is: {orderId}\nshipped date is: {date}\ntracking id is: {trackingId}");
    }
}

class DeliveredOrder : ShippedOrder
{
    internal string deliveryDate;

    public DeliveredOrder(int orderId, string date, int trackingId,string deliveryDate) : base(orderId, date,trackingId)
    {
        this.deliveryDate = deliveryDate;
    }

    public override void GetOrderStatus()
    {
        Console.WriteLine($"order id is: {orderId}\nshipped date is: {date}\ntracking id is: {trackingId}\nexpected delivery date is: {deliveryDate}");
    }
}