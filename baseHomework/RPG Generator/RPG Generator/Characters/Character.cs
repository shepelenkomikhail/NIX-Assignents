namespace RPG_Generator;

public abstract class Character
{
    public double Health { get; set; }
    public double Damage { get; set; }
    public double Speed { get; set; }
    
    protected Character(double health, double damage, double speed)
    {
        Health = health;
        Damage = damage;
        Speed = speed;
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"{Health} / {Damage} / {Speed}");
    }
}