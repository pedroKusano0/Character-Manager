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
}