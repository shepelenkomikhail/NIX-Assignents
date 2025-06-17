namespace RPG_Generator.Factory;

public interface ICharacterFactory
{
    public Character Create(double health, double damage, double speed);
}