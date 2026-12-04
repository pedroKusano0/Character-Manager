public class Game
{
    //attribute
    private List<Character> characters;

    //methods
    public Game()
    {
        characters = new List<Character>();
    }
    public void CreateCharacter(string name, int health, int attack, int defense)
    {
        Character character = new Character(name, health, attack, defense);
        characters.Add(character);
    }
    public void RemoveCharacter(string name)
    {
        Character character = characters.Find(character => character.CharName == name);
        if (character != null)
        {
            characters.Remove(character);
            Console.WriteLine($"Character {name} removed successfully.");
        }
        else
        {
            Console.WriteLine($"Character with name {name} not found.");
        }
    }
    public Character FindCharacter(string name)
    {
        return characters.Find(character => character.CharName == name);
    }
    public void ListCharacters()
    {
        if (characters.Count == 0)
        {
            Console.WriteLine("No characters available.");
            return;
        }
        Console.WriteLine("=========================");
        Console.WriteLine("     Characters List     ");
        Console.WriteLine("=========================");
        for (int i = 0; i < characters.Count; i++)
        {
            Console.WriteLine($"{i+1}- {characters[i].CharName}");
        }
        Console.WriteLine("=========================");
    }
    public void CharacterDetails()
    {
        Console.Write("Enter the name of the character that you want to check the details: ");
        string name = Console.ReadLine();
        Character character = FindCharacter(name);
        if (character == null)
        {
            Console.WriteLine("Character not found. Did you enter the name correctly?");
            return;
        }

        Console.WriteLine("===========================");
        Console.WriteLine("     Character Details     ");
        Console.WriteLine("===========================");

        Console.WriteLine($"Name: {character.CharName}");
        Console.WriteLine($"Health: {character.CharHealth}");
        Console.WriteLine($"Attack: {character.AttackPower}");
        Console.WriteLine($"Defense: {character.DefensePower}");
        Console.WriteLine($"Is Alive? {character.IsAlive}");

    }
    public void AttackCharacter()
    {
        Console.Write("Enter the attacker's name: ");
        string attackerName = Console.ReadLine();
        Character attacker = FindCharacter(attackerName);
        if (attacker == null)
        {
            Console.WriteLine("Character not found. Did you enter the name correctly?");
            return;
        }
        
        Console.Write("Enter the name of the one who'll be attacked: ");
        string targetName = Console.ReadLine();
        Character target = FindCharacter(targetName);
        if (target == null)
        {
            Console.WriteLine("Character not found. Did you enter the name correctly?");
            return;
        }

        attacker.Attack(target);
    }
    public void HealCharacter()
    {
        Console.Write("Enter the name of the character that will be healed: ");
        string name = Console.ReadLine();
        Character character = FindCharacter(name);
        if (character == null)
        {
            Console.WriteLine("Character not found. Did you enter the name correctly?");
            return;            
        }
        character.Heal();
    }
}