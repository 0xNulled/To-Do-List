using System.ComponentModel.Design;

namespace List
{
    internal class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("1: lägg till upgift \n2: Visa alla upgifter \n3: Avsluta");
                MenuChoice choice = GetMenuChoice();
                switch (choice)
                {
                    case MenuChoice.AddTask:
                        {
                            break;
                        }
                    case MenuChoice.ShowTask:
                        {
                            break;
                        }
                    case MenuChoice.Exit:
                        {
                            break;
                        }
                        case MenuChoice.Invalid:
                        {
                            Console.WriteLine("Invalid input, försök igen");
                            break;
                        }
                    default:
                        {
                            Console.WriteLine("Ogiltigt input, försök igen");
                            break;
                        }
                }
            }
        }
        private static MenuChoice GetMenuChoice() {
            string? input = Console.ReadLine();
            if (input != null && int.TryParse(input, out int choice) && Enum.IsDefined(typeof(MenuChoice), choice))
            {
                return (MenuChoice)choice;

            }
                return MenuChoice.Invalid;

        }
    }
}