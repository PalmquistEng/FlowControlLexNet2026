namespace FlowControlLexNet2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MainMenu();
        }

        private static void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("Welcome to the Main Menu! To navigate press the corresponding number");
            Console.WriteLine("1. Enter Age");
            Console.WriteLine("0. Exit");
            Console.Write("Please make a selection: ");
        }


        public static void MainMenu()
        {
            bool exit = false;
            do {
                DisplayMenu();
                ConsoleKeyInfo pressedKey = Console.ReadKey();

                switch (pressedKey.KeyChar)
                {
                    
                    case '1':
                        Console.Write($"{Environment.NewLine}Please enter your age: ");
                        string? input = Console.ReadLine();
                        uint age = uint.TryParse(input, out uint result) ? result : 0;

                        if (age < 20)
                        {
                            Console.WriteLine("Youth price 80kr.");
                        }
                        else if (age > 64)
                        {
                            Console.WriteLine("Senior price 90kr.");
                        }
                        else
                        {
                            Console.WriteLine("Standard price 120kr.");
                        }
                        break;
                    case '0':
                        Console.WriteLine("Application will now exit.");
                        Thread.Sleep(2000);
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid selection");
                        break;
                }

                Console.WriteLine($"{Environment.NewLine}Press any key to return to the main menu...");
                Console.ReadKey();
            } while (!exit);
        }
    }
}
