public class Character
{
    //attributes
    public string CharName{get; private set;}
    public int CharHealth{get; private set;}
    public bool IsAlive => CharHealth > 0;
    public int AttackPower{get; private set;}
    public int DefensePower{get; private set;}

    //methods
    public Character(string name, int health, int attack, int defense)
    {
        if(string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(nameof(name), "Character name cannot be empty.");
        }
        if(health <= 0 || health > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(health), "Health must be between 1 and 100.");
        }
        if(attack < 0 || attack > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(attack), "Attack power must be between 0 and 100.");
        }
        if(defense < 0 || defense > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(defense), "Defense power must be between 0 and 100.");
        }

        this.CharName = name;
        this.CharHealth = health;
        this.AttackPower = attack;
        this.DefensePower = defense;
    }
    public void Attack(Character target)
    {
        if (target == null)
        {
            Console.WriteLine("Target character does not exist!");
            return;
        }
        if(this.IsAlive == false)
        {
            Console.WriteLine($"{this.CharName} cannot attack because they are defeated!");
            return;
        }
        if(target.IsAlive == false)
        {
            Console.WriteLine($"{target.CharName} is already defeated!");
            return;
        }
        if (this == target)
        {
            Console.WriteLine($"{this.CharName} cannot attack themselves!");
            return;
        }
        Console.WriteLine($"{this.CharName} attacks {target.CharName}!");
        target.TakeDamage(this.AttackPower);
    }
    public void TakeDamage(int damage)
    {
        if (this.IsAlive == false)
        {
            Console.WriteLine($"{this.CharName} cannot take damage because they are already defeated!");
            return;
        }
        int ActualDamage = damage - this.DefensePower;
        if(ActualDamage < 0)
        {
            ActualDamage = 0;
        }
        this.CharHealth -= ActualDamage;
        if(this.CharHealth < 0)
        {
            this.CharHealth = 0;
        }
        if (this.IsAlive == true)
        {
            Console.WriteLine($"{this.CharName} takes {ActualDamage} damage! Remaining health: {this.CharHealth}");
        }
        else
        {
            DisplayDefeatedMessage();
        }
    }
    public void Heal()
    {
        if (this.IsAlive == false)
        {
            Console.WriteLine($"{this.CharName} cannot be healed because they are defeated!");
            return;
        }
        this.CharHealth += 10;
        Console.WriteLine($"{this.CharName} heals 10 health points!");
        if(this.CharHealth > 100)
        {
            this.CharHealth = 100;
        }
        Console.WriteLine($"{this.CharName}'s health is now {this.CharHealth}");
    }
    public void DisplayStatus()
    {
        Console.WriteLine("===============================");
        Console.WriteLine("       Character Status        ");        
        Console.WriteLine("===============================");
        Console.WriteLine($"Name: {this.CharName}");
        Console.WriteLine($"Health: {this.CharHealth}");
        Console.WriteLine($"Attack Power: {this.AttackPower}");
        Console.WriteLine($"Defense Power: {this.DefensePower}");
    }
    private void DisplayDefeatedMessage()
    {
        if(this.IsAlive == false)
        {
            Console.WriteLine("===============================");
            Console.WriteLine($"           DEFEATED           ");
            Console.WriteLine("===============================");
            Console.WriteLine($"{this.CharName} has been defeated!");
        }
    }
}
