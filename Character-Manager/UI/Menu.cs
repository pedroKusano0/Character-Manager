public class Menu
{
    private Game game;
    public Menu(Game game)
    {
        this.game = game;
    }
    public void DisplayMenu()
    {
        while (true)
        {
            //main menu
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
            else if (option < 1 || option > 7)
            {
                Console.WriteLine("Invalid input. Number must be one of the options in the menu.");
                continue;
            }

            //create new character option
            if(option == 1)
            {
                int health;
                int attack;
                int defense;

                Console.WriteLine("==============================");
                Console.WriteLine("     Create New Character     ");
                Console.WriteLine("==============================");

                Console.Write("Enter the new character's name: ");
                string name = Console.ReadLine();
                while (true)
                {
                    Console.Write("Enter the new character's health (min 1 - max 100): ");
                    if (!int.TryParse(Console.ReadLine(), out health) || health < 1 || health > 100)
                    {
                        Console.WriteLine("Invalid value. The character's health must be an integer number and be between 1 and 100");
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
                while (true)
                {
                    Console.Write("Enter the new character's attack power (min 1 - max 100): ");
                    if (!int.TryParse(Console.ReadLine(), out attack) || attack < 1 || attack > 100)
                    {
                        Console.WriteLine("Invalid value. The character's attack power must be an integer number and be between 1 and 100");
                        continue;
                    }
                    else
                    {
                        break;
                    }                    
                }
                while (true)
                {
                    Console.Write("Enter the new character's defense power (min 1 - max 100): ");
                    if (!int.TryParse(Console.ReadLine(), out defense) || defense < 1 || defense > 100)
                    {
                        Console.WriteLine("Invalid value. The character's defense power must be an integer number and be between 1 and 100");
                        continue;
                    }
                    else
                    {
                        break;
                    }                    
                }
                
                game.CreateCharacter(name, health, attack, defense);
                Console.WriteLine("Character created successfully!");
            }

            //Remove character option
            else if (option == 2)
            {
                Console.WriteLine("==============================");
                Console.WriteLine("       Remove Character       ");
                Console.WriteLine("==============================");

                Console.Write("Enter the name of the character you want to remove: ");
                string name = Console.ReadLine();
                while (true)
                {
                    Console.Write("Are you sure you want to remove this character? (1 - yes | 0 - no): ");
                    if (!int.TryParse(Console.ReadLine(), out int answer) || answer != 1 && answer != 0)
                    {
                        Console.WriteLine("Invalid input. Try again.");
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
                game.RemoveCharacter(name);
            }
            
            //list characters option
            else if (option == 3)
            {
                game.ListCharacters();
            }

            //view character details option
            else if (option == 4)
            {
                game.CharacterDetails();
            }

            //attack character option
            else if (option == 5)
            {
                game.AttackCharacter();
            }

            //heal character option
            else if (option == 6)
            {
                game.HealCharacter();
            }

            else
            {
                Console.WriteLine("Exiting the program... Thanks for playing!");
                break;
            }
        }
    }
}