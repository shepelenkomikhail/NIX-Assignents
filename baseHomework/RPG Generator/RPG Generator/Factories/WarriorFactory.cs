namespace RPG_Generator.Factory;

public class WarriorFactory: ICharacterFactory
{
    public Character Create(double health, double damage, double speed)
    {
        return new Warrior(health, damage, speed);
    }
}