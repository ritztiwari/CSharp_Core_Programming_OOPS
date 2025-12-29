using System;

public class BankAccountManagement
{
    public long accountNumber;
    protected string accountHolder;
    private double balance;

    public BankAccountManagement(long accountNumber, string accountHolder, double balance)
    {
        this.accountNumber = accountNumber;
        this.accountHolder = accountHolder;
        this.balance = balance;
    }

    public double GetBalance()
    {
        return balance;
    }
    
    public void SetBalance(double balance)
    {
        this.balance = balance;
    }

    public void DisplayBankAccountManagement()
    {
        Console.WriteLine($"account number is: {accountNumber}");
        Console.WriteLine($"account holder name is: {accountHolder}");
        Console.WriteLine($"account balance is: {balance}");
    }
}

class SavingsAccount : BankAccountManagement
{ 
    public SavingsAccount(long accountNumber, string accountHolder, double balance) : base(accountNumber,accountHolder, balance)
    {
    }

    public void DisplaySavingsAccount()
    {
        Console.WriteLine($"account number is: {accountNumber}");
        Console.WriteLine($"account holder name is: {accountHolder}");
        Console.WriteLine($"account balance is: {GetBalance()}");
    }
}