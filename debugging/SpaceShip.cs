using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DebuggingExercise
{
    internal class SpaceShip
    {       
        public string? name; //TODO: name can be null
        public Coordinates Position;

        public SpaceShip(string? name, Coordinates position)
        {
            this.name = name;
            Position = position;
        }

        public void Move(int deltaX, int deltaY)
        {
            Position.X += deltaX;
            Position.Y += deltaY;
        }
    }
}
