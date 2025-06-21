using System.Diagnostics;

namespace TeaPreparation;

class ProgramSync
{
    static void MakeTeaSync()
    {
        BoilWater();
        GetCup();
        GetTeaBag();
        PutTeaBagInCup();
        GetSpoon();
        AddSugar();
        MakeSandwich();
        PourHotWater();
        ServeTea();
    }

    static void BoilWater()
    {
        Console.WriteLine("Boiling Water...");
        Thread.Sleep(20000);
        Console.WriteLine("Water is boiled!");
    }
    
    static void GetCup()
    {
        Console.WriteLine("Getting a cup...");
        Thread.Sleep(500);
        Console.WriteLine("Cup is ready!");
    }

    static void GetTeaBag()
    {
        Console.WriteLine("Getting a tea bag...");
        Thread.Sleep(500);
        Console.WriteLine("Tea bag is ready!");
    }

    static void PutTeaBagInCup()
    {
        Console.WriteLine("Putting tea bag in cup...");
        Thread.Sleep(300);
        Console.WriteLine("Tea bag is in the cup!");
    }

    static void GetSpoon()
    {
        Console.WriteLine("Getting a spoon...");
        Thread.Sleep(300);
        Console.WriteLine("Spoon is ready!");
    }

    static void AddSugar()
    {
        Console.WriteLine("Adding sugar...");
        Thread.Sleep(300);
        Console.WriteLine("Sugar added!");
    }

    static void MakeSandwich()
    {
        Console.WriteLine("Making a sandwich...");
        Thread.Sleep(2000);
        Console.WriteLine("Sandwich is ready!");
    }

    static void PourHotWater()
    {
        Console.WriteLine("Pouring hot water...");
        Thread.Sleep(1500);
        Console.WriteLine("Hot water poured!");
    }

    static void ServeTea()
    {
        Console.WriteLine("Serving tea...");
    }
    
    static void Main()
    {
        Console.WriteLine("=== Synchronous Approach ===");
        var stopwatch = Stopwatch.StartNew();
        MakeTeaSync();
        stopwatch.Stop();
        Console.WriteLine($"Synchronous method took: {stopwatch.ElapsedMilliseconds} ms\n");
    }
}