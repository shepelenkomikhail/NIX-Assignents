namespace RPG_Generator.Factory;

public class RogueFactory : ICharacterFactory
{
    public Character Create(double health, double damage, double speed)
    {
        return new Rogue(health, damage, speed);   
    }   
}