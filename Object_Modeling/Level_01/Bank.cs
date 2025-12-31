
class Bank
{
    public string BankName;

    public Bank(string BankName)
    {
        this.BankName= BankName;
    }

    public void OpenAccount(Customer customer, double initialBalance)
    {
        customer.BankName = this;
        customer.balance = initialBalance;
        Console.WriteLine($"Account opened for {customer.name} at {BankName} with initial balance {initialBalance}");
    }
}

class Customer
{
    public string name;
    public double balance;
    public Bank BankName;

    public Customer(string name)
    {
        this.name = name;
    }

    public void ViewBalance()
    {
        Console.WriteLine($"Customer: {name}, Bank: {BankName.BankName}, Balance: {balance}");
    }
}