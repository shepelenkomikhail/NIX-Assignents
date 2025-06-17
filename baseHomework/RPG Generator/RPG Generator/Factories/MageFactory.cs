namespace RPG_Generator.Factory;

public class MageFactory : ICharacterFactory
{
    public Character Create(double health, double damage, double speed)
    {
        return new Mage(health, damage, speed);
    }
}