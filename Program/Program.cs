using System.ComponentModel.Design;

namespace List
{
    internal class Program
    {
        private static readonly string todoFilePath = "todo.txt";
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("1: lägg till upgift \n2: Visa alla upgifter \n3: Avsluta");
                Console.Write("ditt val:");

                MenuChoice choice = GetMenuChoice();
                switch (choice)
                {
                    case MenuChoice.AddTask:
                    {
                            AddTask();
                            break;
                    }
                    case MenuChoice.ShowTask:
                    {
                            ShowTask();
                            break;
                    }
                    case MenuChoice.Exit:
                    {
                            Console.WriteLine("Tack för att du använde vår app");
                            return;
                    }
                    default:
                    {
                            Console.WriteLine("Ogiltigt input, försök igen");
                            break;
                    }
                }
            }
        }

        private static void ShowTask()
        {
            try
            {
                if (!File.Exists(todoFilePath))
                {
                    Console.WriteLine("Inga uppgifter hittades. Filen todo.text existerar inte");
                    return;
                }
                string[] tasks = File.ReadAllLines(todoFilePath);

                if (tasks.Length == 0)
                {
                    Console.WriteLine("Inga uppgifter i listan");
                    return;
                }

                Console.WriteLine("Din todo lista");
                for (int i = 0; i < tasks.Length; i++)
                {
                    Console.WriteLine($"{i + 1} {tasks[i]}");
                }
                Console.WriteLine($"\n Totalt: {tasks.Length} uppgift(er)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid inläsning av text: {ex}");
            }
        }

        private static void AddTask()
        {
            Console.WriteLine("Skriv in din nya uppgift: ");
            string? task = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(task))
            {
                Console.WriteLine("uppgiften kan inte vara tom!");
                return;
            }
            try
            {
                string taskWithTimestamp = $"[{DateTime.Now:yyyy-MM-dd HH:mm}] {task}";
                File.AppendAllText(todoFilePath, taskWithTimestamp + Environment.NewLine);
                Console.WriteLine("Uppgift tillagd");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fel vid sparande av fil: {ex.Message}");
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