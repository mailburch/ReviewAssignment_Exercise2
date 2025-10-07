namespace DelegateCodingStyleExample
{
    // delegate type
    public delegate void DailyRoutines(string myRoutine);

    class MorningRoutine
    {
        public string userRoutine { get; set; } = "";

        // method that takes a delegate
        public void CheckRoutine(string input, DailyRoutines myRoutine)
        {
            myRoutine(input);
        }

        // these match the delegate
        public void Clock(string input)
        {
            userRoutine += "Clock: " + input + "\n";
        }
        public void Meal(string input)
        {
            userRoutine += "Meal: " + input + "\n";
        }
        public void Drink(string input)
        {
            userRoutine += "Drink: " + input + "\n";
        }
        public void GetReady(string input)
        {
            userRoutine += "Get Ready: " + input + "\n";
        }

        // menu for choices
        public int menu()
        {
            Console.WriteLine("1. Clock\n2. Meal\n3. Drink\n4. Get Ready\n5. Exit");
            string? input = Console.ReadLine();
            int choice;
            while (!int.TryParse(input, out choice) || choice < 1 || choice > 5)
            {
                Console.WriteLine("Invalid input. Enter 1–5.");
                input = Console.ReadLine();
            }
            return choice;
        }

        // show final routine
        public void DisplayRoutine()
        {
            Console.WriteLine("Your morning routine:\n" + userRoutine);
        }

        class Program
        {
            static void Main(string[] args)
            {
                MorningRoutine routine = new MorningRoutine();
                int selection = routine.menu();

                while (selection != 5)
                {
                    switch (selection)
                    {
                        case 1:
                            Console.WriteLine("What do you do when the alarm rings?");
                            string clockInput = ValidateInput(Console.ReadLine());
                            routine.CheckRoutine(clockInput, routine.Clock);
                            break;
                        case 2:
                            Console.WriteLine("What do you do for your meal?");
                            string mealInput = ValidateInput(Console.ReadLine());
                            routine.CheckRoutine(mealInput, routine.Meal);
                            break;
                        case 3:
                            Console.WriteLine("What do you do for your drink?");
                            string drinkInput = ValidateInput(Console.ReadLine());
                            routine.CheckRoutine(drinkInput, routine.Drink);
                            break;
                        case 4:
                            Console.WriteLine("What do you do to get ready?");
                            string readyInput = ValidateInput(Console.ReadLine());
                            routine.CheckRoutine(readyInput, routine.GetReady);
                            break;
                        default:
                            Console.WriteLine("Invalid choice.");
                            break;
                    }
                    selection = routine.menu();
                }

                routine.DisplayRoutine();
            }

            // makes sure input isn't empty
            static string ValidateInput(string? input)
            {
                while (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Input cannot be empty. Try again:");
                    input = Console.ReadLine();
                }
                return input;
            }
        }
    }
}
