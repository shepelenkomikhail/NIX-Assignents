using System.Diagnostics;

namespace TeaMakingAsync;

class ProgramAsync
{
    static async Task BoilWater()
    {
        Console.WriteLine("Boiling water (asynchronously)...");
        await Task.Delay(20000);
        Console.WriteLine("Water has boiled! Turning off the kettle.");
    }
    
    
    static async Task GetCup()
    {
        Console.WriteLine("Getting a cup...");
        await Task.Delay(500);
        Console.WriteLine("Cup is ready!");
    }

    static async Task GetTeaBag()
    {
        Console.WriteLine("Getting a tea bag...");
        await Task.Delay(500);
        Console.WriteLine("Tea bag is ready!");
    }

    static async Task PutTeaBagInCup()
    {
        Console.WriteLine("Putting tea bag in cup...");
        await Task.Delay(500);
        Console.WriteLine("Tea bag is in the cup!");
    }

    static async Task GetSpoon()
    {
        Console.WriteLine("Getting a spoon...");
        await Task.Delay(300);
        Console.WriteLine("Spoon is ready!");
    }

    static async Task AddSugar()
    {
        Console.WriteLine("Adding sugar...");
        await Task.Delay(300);
        Console.WriteLine("Sugar added!");
    }

    static async Task MakeSandwich()
    {
        Console.WriteLine("Making a sandwich...");
        await Task.Delay(2000);
        Console.WriteLine("Sandwich is ready!");
    }

    static async Task PourHotWater()
    {
        Console.WriteLine("Pouring hot water...");
        await Task.Delay(1500);
        Console.WriteLine("Hot water poured!");
    }
    
    static void ServeTea()
    {
        Console.WriteLine("Serving tea...");
    }


    static async Task PrepareIngredientsAsync()
    {
        await GetCup();
        await GetTeaBag();
        await PutTeaBagInCup();
        await GetSpoon();
        await AddSugar();
    }

    static async Task MakeTeaAsync()
    {
        var boilTask = BoilWater();
        var sandwichTask = MakeSandwich();

        await PrepareIngredientsAsync();
        await Task.WhenAll(boilTask, sandwichTask);
        await PourHotWater();
        ServeTea();
    }


    static async Task Main()
    {
        Console.WriteLine("==== Asynchronous Approach ====");
        var stopwatch = Stopwatch.StartNew();
        await MakeTeaAsync();
        stopwatch.Stop();
        Console.WriteLine($"Asynchronous method took: {stopwatch.ElapsedMilliseconds} ms\n");
    }
}