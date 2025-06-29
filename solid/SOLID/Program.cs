namespace SOLID;

class Program
{
    static void Main(string[] args)
    {
        var ship1 = new CodingPrinciples.SOLID_exercises.PirateShip(new CodingPrinciples.SOLID_exercises.Cannon());
        var ship2 = new CodingPrinciples.SOLID_exercises.PirateShip(new CodingPrinciples.SOLID_exercises.Pistol());

        ship1.FireWeapon();
        ship2.FireWeapon();

        var laser = new CodingPrinciples.SOLID_exercises.LaserWeapon();
        laser.Fire(3);
        laser.Recharge();

        var finite = new CodingPrinciples.SOLID_exercises.FiniteWeapon();
        finite.Fire(2);

        var spaceship = new CodingPrinciples.SOLID_exercises.Spaceship("Explorer");

        var solidPlanet = new CodingPrinciples.SOLID_exercises.SolidPlanet
        {
            Name = "Earth",
            Type = "Terrestrial",
            Mass = 5.97,
            AvgTemperature = 15
        };

        var gasGiant = new CodingPrinciples.SOLID_exercises.GasGiantPlanet
        {
            Name = "Jupiter",
            Type = "Gas Giant",
            Mass = 1898,
            AvgTemperature = -145
        };

        var iceGiant = new CodingPrinciples.SOLID_exercises.IceGiantPlanet
        {
            Name = "Neptune",
            Type = "Ice Giant",
            Mass = 102,
            AvgTemperature = -200
        };

        solidPlanet.LandOn(spaceship);
        gasGiant.LandOn(spaceship);
        iceGiant.LandOn(spaceship);

        DisplayInfo displayInfo = new DisplayInfo();

        displayInfo(solidPlanet);
        displayInfo(gasGiant);
        displayInfo(iceGiant);
    }
}