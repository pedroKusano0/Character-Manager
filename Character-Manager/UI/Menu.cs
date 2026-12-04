public class Menu
{
    public int DisplayMenu()
    {
        while (true)
        {
            Console.WriteLine("===============================");
            Console.WriteLine("       Character Manager       ");
            Console.WriteLine("===============================");

            Console.WriteLine("\n1. Create Character");
            Console.WriteLine("2. Remove Character");
            Console.WriteLine("3. List Characters");
            Console.WriteLine("4. View Character Details");
            Console.WriteLine("5. Attack Character");
            Console.WriteLine("6. Heal Character");
            Console.WriteLine("7. Exit");

            Console.Write("\nSelect an option: ");
            
            if(!int.TryParse(Console.ReadLine(), out int option))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                continue;
            }
            else
            {
                return option;
            }
        }
    }
}