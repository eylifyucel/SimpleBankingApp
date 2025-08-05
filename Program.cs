using static SimpleBankingApp.AccountHolderData;
using static SimpleBankingApp.TransactionService;
using static SimpleBankingApp.Utilities;
namespace SimpleBankingApp
{
    static class Program
    {
        public static void Main(string[] args)
        {
            // For the currency symbol
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine();
            WriteCentered("Welcome to the Simple Banking App!", ConsoleColor.Green, true);
            GetAccountHolderName();
            GetAccountNumber();

            // Main transaction loop
            bool continueTransactions = true;
            while (continueTransactions)
            {
                var transactionType = DisplayMenu();
                DetermineTransaction(transactionType);
                continueTransactions = PerformFurtherTransactions();
            }
            Console.ForegroundColor = ConsoleColor.Blue;
            Exit();

        }
    }

}