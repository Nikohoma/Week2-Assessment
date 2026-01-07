using System;
using System.Collections.Generic;
using System.Text;

namespace Assessment2;

public abstract class Transaction
{    
    /// <summary>
    /// Defining properties for Transaction Class.
    /// </summary>
    #region Properties
    public int Id { get; }
    public string Name { get; private set; }
    public DateOnly Date { get; set; }

    public decimal Amount { get; set; }

    public string Description { get; set; }
    #endregion

    /// <summary>
    ///  Constructor for Transaction Class.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="name"></param>
    /// <param name="date"></param>
    /// <param name="amount"></param>
    /// <param name="description"></param>
    protected Transaction(int id, string name, DateOnly date, decimal amount, string description)
    {
        Id = id;
        Name = name;
        Date = date;
        Amount = amount;
        Description = description;
    }

    /// <summary>
    /// Abstract Method to display Transaction Details.
    /// </summary>
    public abstract void Details();



}

/// <summary>
/// Class to track Expenses. Inheriting abstract Transaction class
/// </summary>
public class ExpenseTransaction : Transaction, IReportable
{
    #region Properties
    public string Category { get; set; }  // Office, Travel, Food

    #endregion

    #region Constructor 
    public ExpenseTransaction(int Id, string Name, DateOnly Date, decimal Amount, string Description, string Category) : base(Id, Name,Date,Amount, Description)
    {
        this.Category = Category;

    }
    #endregion

    /// <summary>
    /// Interface Method to get Summary of Expense Transaction
    /// </summary>
    public void GetSummary()
    {
        Console.WriteLine($"\n Id : {Id} , Name : {Name}, Date: {Date}, Amount : {Amount}\nDEscription: {Description}, Category : {Category}\n");
    }

    /// <summary>
    /// Overriden method to display expense details.
    /// </summary>
    public override void Details()
    {
        Console.WriteLine($"\nExpense Transaction Details :\nId: {Id}, Name:{Name}, Date: {Date}, Amount: {Amount}, Description: {Description}, Category : {Category}");
    }

}

/// <summary>
/// Income Transaction Class inheriting from Transaction Base Class. KEeps track of Incoming Funds.
/// </summary>
public class IncomeTransaction : Transaction,IReportable
{

    #region Properties
    public string Source { get; set; } // Main Cash, Bank Transfer
    #endregion

    #region Constructor 
    public IncomeTransaction(int id, string name, DateOnly date, decimal amount, string description, string Source) : base(id, name, date, amount, description)
    {
        this.Source = Source;
    }
    #endregion

    /// <summary>
    ///  Interface Method to get Summary of Income Transaction
    /// </summary>
    public void GetSummary()
    {
        Console.WriteLine($"\n Id : {Id} , Name : {Name}, Date: {Date}, Amount : {Amount}\nDEscription: {Description}, Source: {Source}\n");
    }

    /// <summary>
    /// Overriden method to display income details.
    /// </summary>
    public override void Details()
    {
        Console.WriteLine($"\nIncoming Transaction Details :\nId: {Id}, Name:{Name}, Date: {Date}, Amount: {Amount}, Description: {Description}, Source: {Source}");
    }
}

/// <summary>
/// Interface to get Summary of Transactions
/// </summary>
public interface IReportable
{
    void GetSummary();
}

/// <summary>
/// Ledger class to manage a collection of Transactions. Stores list of transactions.
/// </summary>
/// <typeparam name="T"></typeparam>
class Ledger<T> where T : Transaction
{
    public List<T> Transactions { get; private set; } = new List<T>();

    #region Methods

    public void AddEntry (T entry)
    {
        Transactions.Add(entry);
    }

    /// <summary>
    /// Returns a filtered list of transactions that occurred on the specified date.
    /// </summary>
    /// <param name="date"></param>
    public List<T> GetTransactionsByDate(DateOnly date)
    {
        List<T> results = new List<T>();

        foreach (var item in Transactions)
        {
            if (item.Date == date)
            {
                results.Add(item);
            }
        }
        return results;
    }
    #endregion
}


/// <summary>
/// Static Class Calculation to perform calculations on Transactions. Modifies the data.
/// </summary>
public static class Calculation
{
    #region Calculation Methods
    /// <summary>
    /// Method to calculate Total Amount of Transactions from the Transactions List.
    /// </summary>
    public static decimal CalculateTotal<T>(List<T> transactions) where T: Transaction
    {
        decimal total = 0;
        foreach (var t in transactions)
        {
            total += t.Amount;
        }
        return total;
    }

    /// <summary>
    /// Method to calculate Balance by subtracting total expenses from total income.
    /// </summary>
    /// <param name="totalIncome"></param>
    /// <param name="totalExpense"></param>
    /// <returns></returns>
    public static decimal Balance(decimal totalIncome, decimal totalExpense)
    {
        return totalIncome - totalExpense;
    }

    #endregion


}