using System.Text;

namespace CodingTasks;

internal class CodingTasks
{
    //Problem 1
    //Write a method that gets an input parameter a string.
    //You should write to the console the inverse of this string
    //eg.: apple => elppa
    public void ReadStringFromBackWards(string input)
    {
        // Solution 1
        StringBuilder sb = new StringBuilder(string.Empty);
        
        foreach (var letter in input)
        {
            sb.Insert(0, letter);
        }

        string result = sb.ToString();
        Console.WriteLine(result);
        
        // Solution 2
        Console.WriteLine(new string(input.ToCharArray().Reverse().ToArray()));
        
        // Solution 3
        for (int i = input.Length - 1; i >= 0; i--)
        {
            Console.Write(input[i]);
        }
        Console.WriteLine();
    }

    //Problem 2
    //You get as input parameters an array of integers and two integers : a and b.
    //You have to check if a and b are next to each other in the array
    //return true if they are and false if not
    public bool ConsectutiveInts(int[] numbers, int a, int b)
    {
        // Solution 1
        /*
        for (int i = 0; i < numbers.Length - 2; i++)
        {
            if((numbers[i] == a && numbers[i + 1] == b) || (numbers[i] == b && numbers[i + 1] == a))
               return true;
        }
        return false;
        */
        
        // Solution 2
        return numbers
            .Select((value, index) => new { value, index })
            .Any(x =>
                (x.value == a && x.index < numbers.Length - 1 && numbers[x.index + 1] == b) ||
                (x.value == b && x.index < numbers.Length - 1 && numbers[x.index + 1] == a)
            );
    }

    //Problem 3
    //find the largest number in an array
    public int LargestNumber(int[] numbers)
    {
        // Solution 1
        int maxNum = numbers.Max();
        Console.WriteLine(maxNum);
        //return maxNum;
        // simply return numbers.Max();
        
        // Solution 2
        int currMax = 0;

        foreach (var num in numbers)
        {
            currMax = num > currMax ? num : currMax;
        }
        
        Console.WriteLine(currMax);
        //return currMax;
        
        // Solution 3
        Array.Sort(numbers);
        Console.WriteLine(numbers[^1]);
        return numbers[^1];
    }
}
