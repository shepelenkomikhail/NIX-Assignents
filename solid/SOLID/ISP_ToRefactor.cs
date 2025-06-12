using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CodingPrinciples.SOLID_exercises
{
    public interface IFireble
    {
        public void Fire(int i);
    }

    public interface IRechargeable
    {
        public void Recharge();
    }

    class LaserWeapon : IFireble, IRechargeable
    {
        public void Fire(int i)
        {
            for (int j = 0; j < i; j++)
            {
                Console.WriteLine("pew pew");
            }
        }
        public void Recharge()
        {
            Console.WriteLine("bzzzzzz");
        }
    }

    class FiniteWeapon : IFireble
    {
        public void Fire(int i)
        {

            Console.WriteLine("Thoom! Thoom!");
        }
    }
}
