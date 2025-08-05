namespace SimpleBankingApp
{
    public class Validations
    {
        public static bool ValidateAccHolderName(string accountHolderInput)
        {
            if (string.IsNullOrWhiteSpace(accountHolderInput))
            {
                Console.WriteLine("Name cannot be empty!");
                return false;
            }
            if (accountHolderInput.Any(c => !char.IsLetter(c) && c != ' '))
            {
                Console.WriteLine("Name can only contain letters and spaces!");
                return false;
            }
            var parts = accountHolderInput.Trim().Split(' ');
            if (parts.Length < 2 || string.IsNullOrWhiteSpace(parts[0]) || string.IsNullOrWhiteSpace(parts[1]))
            {
                Console.WriteLine("Please enter your full name (first and last name, separated by a space)!");
                return false;
            }
            return true;
        }

        public static bool ValidateAccNumber(string accountNumberInput)
        {
            if (!int.TryParse(accountNumberInput, out int number))
            {
                Console.WriteLine("Account number must be numeric!");
                return false;
            }
            if (number < 10000000 || number > 99999999)
            {
                Console.WriteLine("Account number must be exactly 8 digits!");
                return false;
            }
            return true;
        }
    }
}