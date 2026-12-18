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

        private static void EnterAgeAndDisplayPrice()
        {
            Console.Write($"{Environment.NewLine}Please enter your age: ");
            string? input = Console.ReadLine();

            if (uint.TryParse(input, out uint age))
            {
                if (age < 20)
                {
                    Console.WriteLine("Youth price: 80kr.");
                }
                else if (age > 64)
                {
                    Console.WriteLine("Senior price: 90kr.");
                }
                else
                {
                    Console.WriteLine("Standard price: 120kr.");
                }
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid age.");
            }
        }

        private static void ExitApplication()
        {
            Console.WriteLine($"{Environment.NewLine}Application will now exit.");
            Thread.Sleep(2000);
        }

        private static void InvalidSelection()
        {
            Console.WriteLine($"{Environment.NewLine}Invalid selection");
        }

        private static void PressAnyKeyToContinue()
        {
            Console.WriteLine($"{Environment.NewLine}Press any key to return to the main menu...");
            Console.ReadKey();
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
                        EnterAgeAndDisplayPrice();
                        break;
                    case '0':
                        ExitApplication();
                        exit = true;
                        break;
                    default:
                        InvalidSelection();                   
                        break;
                }

                if (!exit)
                {
                    PressAnyKeyToContinue();
                }

            } while (!exit);
        }
    }
}
