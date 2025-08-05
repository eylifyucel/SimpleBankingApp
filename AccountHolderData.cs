using static SimpleBankingApp.Validations;
using static SimpleBankingApp.Utilities;
namespace SimpleBankingApp
{
    public static class AccountHolderData
    {
        private static string _accountHolderName = "";
        private static int _accountNumber = 0;
         public static void GetAccountHolderName()
        {
            bool valid = false;
            while (!valid)
            {
                WriteColored("Please enter your full name: ", ConsoleColor.Blue, false);
                var userInput = Console.ReadLine()!.Trim();
                valid = ValidateAccHolderName(userInput);
                if (valid)
                {
                    _accountHolderName = userInput.Trim();
                }
            }
        }
        public static void GetAccountNumber()
        {
            bool valid = false;
            while (!valid)
            {
                WriteColored("Please enter your account number: ", ConsoleColor.Blue, false);
                var userInput = Console.ReadLine()!.Trim();
                valid = ValidateAccNumber(userInput);
                if (valid)
                {
                    _accountNumber = int.Parse(userInput);
                }
            }
        }
    }
}