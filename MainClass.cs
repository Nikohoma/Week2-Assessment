

using Assessment2;

namespace MainClass;

public class MainClass
{
    public static void Main(string[] args)
    {
        #region Instances

        #region Income Ledger Instance
        Ledger<IncomeTransaction> incomeLedger = new Ledger<IncomeTransaction>(); // Creating Ledger to track Incoming Funds.

        // Income Transaction Object Creation. Adding Incoming Funds to the Income Ledger
        IncomeTransaction income1 = new IncomeTransaction(1, "Adding Funds", DateOnly.FromDateTime(DateTime.Today), 500m, "Refilling Ledger for Today", "Main Cash");
        incomeLedger.AddEntry(income1);
        #endregion


        #region Expense Ledger Instance
        Ledger<ExpenseTransaction> expenseLedger = new Ledger<ExpenseTransaction>();  // Creating Ledger for Tracking Expenses

        // Adding Expenses to the Expense Ledger
        ExpenseTransaction expense1 = new ExpenseTransaction(2, "Refreshments", DateOnly.FromDateTime(DateTime.Today), 15m, "Tea for the Team", "Food");
        ExpenseTransaction expense2 = new ExpenseTransaction(3, "Stationary", DateOnly.FromDateTime(DateTime.Today), 20m, "Stationary bought", "Office");
        expenseLedger.AddEntry(expense1);
        expenseLedger.AddEntry(expense2);
        #endregion

        

        #region Summary of the Ledger

        /// Getting Summary for the Income Ledger
        Console.WriteLine("\nIncome Ledger Summary: ");
        foreach(var t in incomeLedger.Transactions)
        {
            t.GetSummary();
        }

        // Getting Summary for the Expense Ledger
        Console.WriteLine("\nExpense Ledger Summary: ");
        foreach (var e in expenseLedger.Transactions)
        {
            e.GetSummary();
        }
        #endregion

        #region Transactions Filtering by Date
        DateOnly date = DateOnly.FromDateTime(DateTime.Today);
        Console.WriteLine($"\nTransactions on {date}\n");

        /// Income Ledger Transactions by Date.
        List<IncomeTransaction> incomingTransactionsByDate= incomeLedger.GetTransactionsByDate(date);
        Console.WriteLine("\nIncoming Transactions");
        foreach(var t in incomingTransactionsByDate)
        {
            t.GetSummary();
        }

        // Expense Ledger Transaction by Date
        List<ExpenseTransaction> expensesbyDate = expenseLedger.GetTransactionsByDate(date);
        Console.WriteLine("\nExpense Transactions");
        foreach (var t in expensesbyDate)
        {
            t.GetSummary();
        }
        #endregion

        #region Income, Expense and Balance Calculation

        Console.WriteLine("\nLedger Calculations: \n");        
        decimal TotalIncome = Calculation.CalculateTotal(incomeLedger.Transactions);
        Console.WriteLine($"Total Income: {TotalIncome}");
        decimal TotalExpense = Calculation.CalculateTotal(expenseLedger.Transactions);
        Console.WriteLine($"Total Expense: {TotalExpense}");
        decimal NetBalance = Calculation.Balance(TotalIncome, TotalExpense);
        Console.WriteLine($"Net Balance: {NetBalance}");
        #endregion

        #endregion
    }
}