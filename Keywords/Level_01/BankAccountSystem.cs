using System;

internal class BankAccountSystem
{
    // readonly variable account number and other static and non static variables.
    private readonly long accountNumber;
    private string accountHolderName;
    public static string bankName = "state bank of india";
    public static int totalAccounts;

    // parameterised constructor call
    public BankAccountSystem(long accountNumber,string accountHolderName)
    {
        this.accountNumber = accountNumber;
        this.accountHolderName = accountHolderName;
        totalAccounts++;
    }

    //get method for account number.
    public long GetAccountNumber()
    {
        return accountNumber;
    }

    //static methods for total accounts in the bank that can be access by class name.
    public static void GetTotalAccounts()
    {
        Console.WriteLine($"total no. of Accounts are: {totalAccounts}");
    }

    // displaying details of user.
    public void DisplayBankDetails()
    {
        Console.WriteLine($"account number is: {accountNumber} \naccount holder name is: {accountHolderName} \nbank name is: {bankName}\n");
    }
}