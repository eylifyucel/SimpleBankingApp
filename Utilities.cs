namespace SimpleBankingApp
{
    public static class Utilities
    {
        public static void WriteCentered(string message, ConsoleColor color, bool newLine = true)
        {
            int windowWidth = Console.WindowWidth;
            int messageLength = message.Length;
            int leftPadding = Math.Max((windowWidth - messageLength) / 2, 0);
            string paddedMessage = new string(' ', leftPadding) + message;
            WriteColored(paddedMessage, color, newLine);
        }

        public static void WriteColored(string message, ConsoleColor color, bool newLine = true)
        {
            var previousColor = Console.ForegroundColor;
            Console.ForegroundColor = color;
            if (newLine)
                Console.WriteLine(message);
            else
                Console.Write(message);
            Console.ForegroundColor = previousColor;
        }
        public static void Exit()
        {
            for (int i = 0; i < 5; i++)
            {
                Console.Clear();
                if (i % 2 == 0)
                    WriteCentered(". . . ", ConsoleColor.Red, true);
                    Thread.Sleep(450); 
            }
            WriteCentered(">> Exited << ", ConsoleColor.Red, true);
            Thread.Sleep(1000); 
            Console.ForegroundColor = ConsoleColor.White;
            Environment.Exit(0);
        }


    }
}