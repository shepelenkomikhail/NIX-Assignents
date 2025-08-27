namespace CodingTasks;

class Program
{
    static void Main(string[] args)
    {
        CodingTasks ct = new CodingTasks();

        ct.ReadStringFromBackWards("apple");
        
        bool res = ct.ConsectutiveInts([1, 3, 5, 6, 7, 23, 435, 2], 6,7);
        Console.WriteLine(res);
        res = ct.ConsectutiveInts([1, 3, 5, 6, 7, 23, 435, 2], 7,6);
        Console.WriteLine(res);
        res = ct.ConsectutiveInts([1, 3, 5, 6, 7, 23, 435, 2], 6,8);
        Console.WriteLine(res);
        
        ct.LargestNumber([1, 3, 5, 6, 7, 23, 435, 2]);
    }
}