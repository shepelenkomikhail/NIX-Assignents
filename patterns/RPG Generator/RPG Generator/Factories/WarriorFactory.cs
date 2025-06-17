namespace RPG_Generator.Factory;

public class WarriorFactory: ICharacterFactory
{
    public Character Create()
    {
        return new Warrior();
    }
}