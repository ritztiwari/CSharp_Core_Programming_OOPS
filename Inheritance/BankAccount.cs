// super most class.
class BankAccount
{
    public string accountNumber;
    public double balance;

    public BankAccount(string accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        this.balance = balance;
    }

    public void DisplayBasicInfo()
    {
        Console.WriteLine($"Account Number: {accountNumber}");
        Console.WriteLine($"Balance: {balance}");
    }
}

//Savings Account 
class SavingsAccount : BankAccount
{
    public double interestRate;

    public SavingsAccount(string accountNumber, double balance, double interestRate)
        : base(accountNumber, balance)
    {
        interestRate = interestRate;
    }

    public void DisplayAccountType()
    {
        Console.WriteLine("\nAccount Type: Savings Account");
        DisplayBasicInfo();
        Console.WriteLine($"Interest Rate: {interestRate}%");
    }
}

// checking account class 
class CheckingAccount : BankAccount
{
    public double withdrawalLimit;

    public CheckingAccount(string accountNumber, double balance, double withdrawalLimit)
        : base(accountNumber, balance)
    {
        this.withdrawalLimit = withdrawalLimit;
    }

    public void DisplayAccountType()
    {
        Console.WriteLine("\nAccount Type: Checking Account");
        DisplayBasicInfo();
        Console.WriteLine($"Withdrawal Limit: {withdrawalLimit}");
    }
}

//Fixed Deposit Account
class FixedDepositAccount : BankAccount
{
    public int lockInPeriod;

    public FixedDepositAccount(string accountNumber, double balance, int lockInPeriod)
        : base(accountNumber, balance)
    {
        this.lockInPeriod = lockInPeriod;
    }

    public void DisplayAccountType()
    {
        Console.WriteLine("\nAccount Type: Fixed Deposit Account");
        DisplayBasicInfo();
        Console.WriteLine($"Lock-in Period: {lockInPeriod} months");
    }
}
