using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Math;

namespace _0730_Test
{
    public class ShapeCalculator
    {
        public double AreaCalculator(object shape)
        {
            switch (shape)
            {
                case Rectangle rectangle:
                    return rectangle.Height * rectangle.Width;
                case Circle circle:
                    return Math.PI * circle.Radius;
                case Triangle triangle:
                    return 0.5 * triangle.BaseLength * triangle.Height;
                case Square square:
                    return square.SideLength * square.SideLength;
                default:
                    throw new Exception("Unknoown shape");
            }
        }
    }

}
