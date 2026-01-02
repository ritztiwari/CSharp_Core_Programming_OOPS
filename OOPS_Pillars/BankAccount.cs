//4.Banking System
//Description: Create a banking system with different account types:
//● Define an abstract class BankAccount with fields like accountNumber, holderName,
//and balance.
//● Add methods like Deposit(double amount), Withdraw(double amount), and an abstract
//method CalculateInterest().
//● Implement subclasses SavingsAccount and CurrentAccount with unique interest
//calculations.
//● Create an interface ILoanable with methods ApplyForLoan() and
//CalculateLoanEligibility().
//● Use encapsulation to secure account details and restrict unauthorized access.
//● Demonstrate polymorphism by processing different account types and calculating
//interest dynamically.

// Interface that defines loan-related services
// Any bank account offering loans must implement these methods
public interface ILoanable
{
    // Allows customer to apply for a loan
    void ApplyForLoan(double amount);

    // Determines whether the customer is eligible for a loan
    bool CalculateLoanEligibility();
}


// Abstract base class representing a generic bank account
public abstract class BankAccount
{
    // Private fields protect sensitive account information (Encapsulation)
    private string accountNumber;
    private string holderName;
    private double balance;

    // Constructor initializes account details
    public BankAccount(string accountNumber, string holderName, double balance)
    {
        this.accountNumber = accountNumber;
        this.holderName = holderName;
        this.balance = balance;
    }

    // Public properties allow controlled access to account data
    public string AccountNumber
    {
        get { return accountNumber; }
        set { accountNumber = value; }
    }

    public string HolderName
    {
        get { return holderName; }
        set { holderName = value; }
    }

    public double Balance
    {
        get { return balance; }
        set { balance = value; }
    }

    // Deposits money into the account
    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
        }
        else
        {
            Console.WriteLine("amount should be greator than 0");
        }
    }

    // Withdraws money from the account
    public void Withdraw(double amount)
    {
        if (balance > amount)
        {
            balance -= amount;
        }
        else
        {
            Console.WriteLine("cash can't be dispense");
        }
    }

    // Abstract method forces each account type to define its own interest calculation
    public abstract double CalculateInterest();

    // Displays basic account information
    public virtual void Display()
    {
        Console.WriteLine($"Account No: {accountNumber}");
        Console.WriteLine($"Account Holder's Name: {holderName}");
        Console.WriteLine($"Balance: {balance}");
    }
}


// Represents a savings bank account
class SavingsAccount : BankAccount, ILoanable
{
    // Constructor passes details to base class
    public SavingsAccount(string accountNumber, string holderName, double balance)
        : base(accountNumber, holderName, balance) { }

    // Checks if savings account holder is eligible for loan
    public bool CalculateLoanEligibility()
    {
        return Balance > 50000;
    }

    // Displays loan request details
    public void ApplyForLoan(double amount)
    {
        Console.WriteLine($"savings account requested loan for : Rs{amount}");
    }

    // Calculates interest specific to savings account
    public override double CalculateInterest()
    {
        return Balance * 0.04;
    }
}


// Represents a current bank account
class CurrentAccount : BankAccount, ILoanable
{
    // Constructor passes details to base class
    public CurrentAccount(string accountNumber, string holderName, double balance)
        : base(accountNumber, holderName, balance) { }

    // Checks if current account holder is eligible for loan
    public bool CalculateLoanEligibility()
    {
        return Balance > 100000;
    }

    // Displays loan request details
    public void ApplyForLoan(double amount)
    {
        Console.WriteLine($"current account requested loan for : Rs{amount}");
    }

    // Calculates interest specific to current account
    public override double CalculateInterest()
    {
        return Balance * 0.06;
    }
}
