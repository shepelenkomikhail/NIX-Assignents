namespace _0730_Test
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!\n");

            //TASK 1 - ShapeCalculator
            //refactor the ShapeCalculator class (and how it's used here)
            Console.WriteLine("Shape Calculator:");

            ShapeCalculator calculator = new ShapeCalculator();

            Circle circle = new Circle(5);
            double circleArea = calculator.AreaCalculator(circle);
            Console.WriteLine("Area of Circle: " + circleArea);

            Rectangle rectangle = new Rectangle(5, 10);
            double rectangleArea = calculator.AreaCalculator(rectangle);
            Console.WriteLine("Area of Rectangle: " + rectangleArea);

            Triangle triangle = new Triangle(5, 10);
            double triangleArea = calculator.AreaCalculator(triangle);
            Console.WriteLine("Area of Triangle: " + triangleArea);

            Square square = new Square(5);
            double squareArea = calculator.AreaCalculator(square);
            Console.WriteLine("Area of Square: " + squareArea);

            Console.WriteLine();

            //TASK 2 - FizzBuzz
            Console.WriteLine("FizzBuzz:");
            FizzBuzz(30);
            Console.WriteLine();

            //TASK 3 - ParanthesisCheck
            Console.WriteLine("Paranthesis Check");

            bool pc1 = ParanthesisCheck("((sadk samdk )");
            Console.WriteLine($"Should be FAlSE: {pc1}");
            bool pc2 = ParanthesisCheck("(blasl(bk)nlj)kl");
            Console.WriteLine($"Should be TRUE: {pc2}");
            bool pc3 = ParanthesisCheck("))((");
            Console.WriteLine($"Should be FAlSE: {pc3}");

            Console.WriteLine();

        }

        //TASK 2
        //Write a method where you get an integer i as input parameters.
        //Starting from 0 you should go through every number till i (inclusive)
        //and write them to the console in a new line
        //If the number is divisable by 3 , instead of the number write to the console: "Fizz"
        //If it can be divided by 5 write: "Buzz"
        //It it can be divided by both write: "FizzBuzz"
        public static void FizzBuzz(int i)
        {
            string output = string.Empty;

            for (int j = 0; j <= i; j++)
            {
                output =
                    j % 3 == 0 && j % 5 == 0 ? "FizzBuzz" :
                    j % 3 == 0 ? "Fizz" :
                    j % 5 == 0 ? "Buzz" :
                    j.ToString();
                Console.WriteLine(output);
            }
        }

        //TASK 3
        //You get as input parameters a string
        //check if in that string every opening paranthesis has a closing pair
        //if they do return true; else return false
        //eg.: ((sadk samdk ) => return false
        //eg.: (blasl(bk)nlj)kl => return true
        public static bool ParanthesisCheck(string input)
        {
            Stack<char> stack = new Stack<char>();
            foreach (char c in input)
            {
                if(c.Equals("(") || c.Equals(")"))
                    if (stack.Count != 0)
                        stack.Push(c);
                    else
                        return CheckOppositeParanthesis(c, stack.Pop());
                
            }
        }

        public bool CheckOppositeParanthesis(char paranthesis, char stackParanthesis)
        {
            
        }


    }
}
