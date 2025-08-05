using static SimpleBankingApp.Utilities;
namespace SimpleBankingApp
{
    public static class TransactionService
    {
        private const decimal minBalance = 100;
        private static decimal _balance = 200;
        private static TransactionType transactionType = 0;
        public static TransactionType DisplayMenu()
        {
            Console.WriteLine();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("Please choose an option:");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. WithDraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Exit");
            Console.WriteLine();
            Console.Write("Enter your option: ");
            Console.ForegroundColor = ConsoleColor.White;

            if (int.TryParse(Console.ReadLine()!, out int input) && input >= 1 && input <= 4)
            {
                transactionType = (TransactionType)input;
                return transactionType;
            }

            WriteColored("Invalid input, please enter a number between 1 and 4.", ConsoleColor.Red, true);
            return 0;

        }
        public static void DetermineTransaction(TransactionType transactionType)
        {
            var transactionTypeInput = (int)transactionType;
            switch (transactionTypeInput)
            {
                case 1:
                    PerformTransaction(TransactionType.Deposit);
                    break;
                case 2:
                    PerformTransaction(TransactionType.Withdraw);
                    break;
                case 3:
                    WriteColored("Your current balance is: ", ConsoleColor.Blue, false);
                    Console.WriteLine($"{_balance:F2} ₺");
                    break;
                case 4:
                    Exit();
                    break;
            }
        }

        public static void PerformTransaction(TransactionType transactionType)
        {
            decimal amount = 0;
            bool validAmount = false;

            WriteColored($"Enter {transactionType} amount: ", ConsoleColor.Blue, false);

            while (!validAmount)
            {
                var input = Console.ReadLine();
                validAmount = decimal.TryParse(input, out amount) && amount > 0;
                if (!validAmount)
                {
                    WriteColored("Invalid input, please enter a positive number.", ConsoleColor.Red, true);
                    WriteColored($"Enter {transactionType} amount: ", ConsoleColor.Blue, false);
                }
            }

            if (transactionType == TransactionType.Deposit)
                Deposit(amount);
            else if (transactionType == TransactionType.Withdraw)
                Withdraw(amount);

        }

        public static bool PerformFurtherTransactions()
        {
            while (true)
            {
                Console.WriteLine();
                WriteColored("Would you like to do another operation?", ConsoleColor.Blue, true);
                var answer = Console.ReadLine();

                if (answer == null)
                {
                    WriteColored("Invalid input, please try again.", ConsoleColor.Red, true);
                    continue;
                }
                else if (answer.Equals("yes", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
                else if (answer.Equals("no", StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
                else
                {
                    WriteColored("Invalid input, please enter 'yes' or 'no'.", ConsoleColor.Red, true);
                }
            }
        }

        public static decimal Deposit(decimal depositValue)
        {
            _balance += depositValue;
            WriteColored($"Your new balance is: ", ConsoleColor.Blue, false);
            Console.Write($"{_balance:F2} ₺");
            return _balance;

        }
        public static decimal Withdraw(decimal withDrawValue)
        {
            if (withDrawValue > _balance)
            {
                Console.WriteLine();
                WriteColored("You don't have enough money!  ", ConsoleColor.Red, false);
                return _balance;
            }
            else if (_balance - withDrawValue < minBalance)
            {
                Console.WriteLine();
                WriteColored("You can't withdraw money you've reached minimum balance!  ", ConsoleColor.Red, false);
                Console.ForegroundColor = ConsoleColor.White;
                return _balance;
            }
            else if (withDrawValue <= 0)
            {
                Console.WriteLine();
                WriteColored("You can't withdraw a negative amount or zero!  ", ConsoleColor.Red, false);
                return _balance;
            }
            _balance -= withDrawValue;
            WriteColored($"Your new balance is: ", ConsoleColor.Blue, false);
            Console.Write($"{_balance:F2} ₺");
            return _balance;
        }

    }
}
