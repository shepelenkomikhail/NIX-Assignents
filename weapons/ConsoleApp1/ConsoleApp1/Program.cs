namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        var stunTorpedo = new StunTorpedo("Stun Torpedo", 40);
        var laserCannon = new LaserCannon("Laser Cannon", 100);
        var stunGun = new StunGun("Stun Gun", 25);
        var lightsaber = new SparklyLightsaber("Sparkly Lightsaber", 90);
        
        stunTorpedo.Attack();
        laserCannon.Attack();
        stunGun.Attack();
        lightsaber.Attack();
        
        stunTorpedo.PrintAttacks();
        
        stunTorpedo.Stun();
        stunGun.Stun();
        
        stunTorpedo.Recharge();
        laserCannon.Recharge();
        stunGun.Recharge();
    }
}

interface IRecharge
{
    void Recharge();
}

interface IStun
{
    void Stun();
}

abstract class Weapon
{
    protected string Name { get; init ; }
    protected int Damage { get; init; }

    protected static int Attacks;

    public virtual void Attack()
    {
        Console.WriteLine($"Attack using {Name} weapon");
    }

    public void PrintAttacks()
    {
        Console.WriteLine($"Attacks made: {Attacks}");
    }
}

abstract class DeploymentWeapon : Weapon, IRecharge
{
    public void Recharge()
    {
        Console.WriteLine($"Recharging {Name} weapon"); 
    }
}

abstract class CloseRangeWeapon : Weapon
{
    
}

class StunTorpedo : DeploymentWeapon, IStun
{
    public StunTorpedo(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }

    public void Stun()
    {
       Console.WriteLine($"Stun using {Name} weapon"); 
    }

    public override void Attack()
    {
        Attacks++;
        Console.WriteLine($"Attacking with {Name}!");
    }
}

class LaserCannon : DeploymentWeapon
{
    public LaserCannon(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }
    
    public override void Attack()
    {
        Attacks++;
        Console.WriteLine($"Attacking with {Name}!");
    }
    
}

class StunGun : CloseRangeWeapon, IStun, IRecharge
{
    public StunGun(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }
    
    public override void Attack()
    {
        Attacks++;
        Console.WriteLine($"Attacking with {Name}!");
    }
    
    public void Stun()
    {
        Console.WriteLine($"Stun using {Name} weapon"); 
    }

    public void Recharge()
    {
        Console.WriteLine($"Recharging {Name} weapon"); 
    }
}

class SparklyLightsaber : CloseRangeWeapon
{
    public SparklyLightsaber(string name, int damage)
    {
        Name = name;
        Damage = damage;
    }
    
    public override void Attack()
    {
        Attacks++;
        Console.WriteLine($"Attacking with {Name}!");
    }
}