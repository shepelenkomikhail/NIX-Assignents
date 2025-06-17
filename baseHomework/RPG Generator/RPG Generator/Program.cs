using RPG_Generator.Factory;

namespace RPG_Generator;

class Program
{
    static void Main(string[] args)
    {
        WarriorFactory warriorFactory = new WarriorFactory();
        MageFactory mageFactory = new MageFactory();
        RogueFactory rogueFactory = new RogueFactory();

        var warrior = warriorFactory.Create(10.2, 23.4, 43.1);
        var mage = mageFactory.Create(73.3, 32.4, 45.6);
        var rogue = rogueFactory.Create(21.3, 43.3, 45.6);
        
        warrior.DisplayInfo();
        mage.DisplayInfo();
        rogue.DisplayInfo();
    }
}