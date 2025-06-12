using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPrinciples.SOLID_exercises
{
    public interface IFiring    //IFirable is defined in other class the calls an Error, that's why weird naming
    {
        public void Fire();
    }
    
    //high-level module
    class PirateShip
    {
        private IFiring _fire;

        public PirateShip(IFiring fire)
        {
            _fire = fire;
        }

        public void FireWeapon()
        {
            _fire.Fire();
        }
    }

    //low-level module
    class Cannon : IFiring
    {
        public void Fire()
        {
            Console.WriteLine("Cannonbaaaaaalls!!!!!");
        }
    }

    class Pistol : IFiring
    {
        public void Fire()
        {
            Console.WriteLine("pew?");
        }
    }
}
