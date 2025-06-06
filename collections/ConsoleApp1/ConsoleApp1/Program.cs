using System.Data;

namespace ConsoleApp1;

class Program
{
    static void Main(string[] args)
    {
        Task1 task1 = new Task1();
        task1.execute();

        Task2 task2 = new Task2();
        task2.execute();

        Task3 task3 = new Task3();
        task3.execute();
        
        Task4 task4 = new Task4();
        task4.execute();
        
        Task5 task5 = new Task5();
        task5.execute();
        
        Task6 task6 = new Task6();
        task6.execute();
        
        Task7 task7 = new Task7();
        task7.execute();
    }
}

public class Task1
{
    public void execute()
    {
        Console.WriteLine("--------------- TASK 1 ---------------");
        Random random = new Random();
        List<CrewMember> crewMembers = new List<CrewMember>();
        
        for (int i = 0; i < 25; i++)
        {
            string crewName = "Member " + i;
            int crewCountTask = random.Next(1, 100);
            
            CrewMember crewMember = new CrewMember(crewName, crewCountTask);
            crewMembers.Add(crewMember);
        }
        
        SortedDictionary<int, List<string>> ranking = new SortedDictionary<int, List<string>>(
            Comparer<int>.Create((x, y) => y.CompareTo(x)));

        foreach (var crewMember in crewMembers)
        {
            if (!ranking.ContainsKey(crewMember.CountTask))
            {
                ranking[crewMember.CountTask] = new List<string>();
            }
            else
            {
                ranking[crewMember.CountTask].Add(crewMember.Name); 
            }
        }
        
        Console.WriteLine("Top 5 most productive crew members:");
        int topCount = 0;

        foreach (var entry in ranking)
        {
            foreach (string name in entry.Value)
            {
                Console.WriteLine($"{name}: {entry.Key} tasks");
                topCount++;
                if (topCount == 5)
                    return;
            }
        }
    } 
    
    private struct CrewMember
    {
        public string Name { get; set; }
        public int CountTask { get; set; }

        public CrewMember(string name, int countTask)
        {
            Name = name;
            CountTask = countTask;
        }
    }
}

public class Task2
{
    public void execute()
    {
        Console.WriteLine("--------------- TASK 2 ---------------");

        List<CargoItem> cargoItems = new List<CargoItem>();
        HashSet<ulong> uniqueKeys = new HashSet<ulong>();
        
        Random random = new Random();
        for (int i = 0; i < 1000; i++)
        {
            ulong cargoKey = (ulong)random.Next(1, 201);
            uniqueKeys.Add(cargoKey);
            
            double cargoMass = Math.Round(random.NextDouble() * 100, 2); 
            double cargoVolume = Math.Round(random.NextDouble() * 50, 2);

            CargoItem cargoItem = new CargoItem(cargoKey, cargoMass, cargoMass);
            cargoItems.Add(cargoItem);
        }
        
        Console.WriteLine($"Total cargo items: {cargoItems.Count}");
        Console.WriteLine($"Unique sample types: {uniqueKeys.Count}");
    }
    
    private struct CargoItem
    {
        public ulong Key { get; set; }
        public double Mass { get; set; }
        public double Volume { get; set; }

        public CargoItem(ulong key, double mass, double volume)
        {
            Key = key;
            Mass = mass;
            Volume = volume;
        }
    }
}

public class Task3
{
    public void execute()
    {
        Console.WriteLine("--------------- TASK 3 ---------------");

        Dictionary<string, int> cargoHold = new Dictionary<string, int>();
        cargoHold.Add("TypeA", 4);
        cargoHold.Add("TypeB", 8);
        cargoHold.Add("TypeC", 2);

        Console.Write("Enter sample type to get info: ");
        string type = Console.ReadLine();

        if (type != null && cargoHold.ContainsKey(type))
        {
            int unitOccupation = cargoHold[type];
            Console.WriteLine($"Sample type '{type}' occupies {unitOccupation} universal storage units.");
        }
        else
        {
            Console.WriteLine($"Sample type '{type}' not found.");
        }

        Console.Write("Enter sample type to remove: ");
        string typeRemove = Console.ReadLine();

        if (typeRemove != null && cargoHold.Remove(typeRemove))
        {
            Console.WriteLine($"Sample type {typeRemove} removed from the cargo hold.");
        }
        else
        {
            Console.WriteLine($"Sample type {typeRemove} not found.");
        }

        if (cargoHold.Count > 0)
        {
            Random random = new Random();
            int index = random.Next(cargoHold.Count);
            var randomSample = cargoHold.ElementAt(index);

            Console.WriteLine($"Random sample type: {randomSample.Key} occupies {randomSample.Value} storage units.");
            cargoHold.Remove(randomSample.Key);
        }
        else
        {
            Console.WriteLine("No sample types left in the cargo hold.");
        }

        Console.WriteLine($"Remaining sample types in cargo hold: {cargoHold.Count}");
    }
    
    
}

public class Task4
{
    private struct CargoAction
    {
        public long SampleType { get; set; }
        public int Amount { get; set; }

        public CargoAction(long sampleType, int amount)
        {
            SampleType = sampleType;
            Amount = amount;
        } 
    }

    public void execute()
    {
        Stack<CargoAction> actions = new Stack<CargoAction>();
        actions.Push(new CargoAction(1, 50));
        actions.Push(new CargoAction(1, 30));
        actions.Push(new CargoAction(1, 20));
        actions.Push(new CargoAction(1, 34));

        while (actions.Count > 0)
        {
            Console.WriteLine("Undo the last operation? (Y/N)");
            string isReturn = Console.ReadLine();

            if (isReturn != "Y") continue;
            CargoAction action = actions.Pop();
            Console.WriteLine($"Returned to cargo hold: {action.Amount} UEX of type {action.SampleType}");
        }
    }
}

public class Task5
{
    private class CargoItem
    {
        public long Code {get; set;}
        public int Amount { get; set; }
        public DateTime LoadDate { get; set; }
        public string ShipName { get; set; }
        public string Keeper { get; set; }

        public CargoItem(long code, int amount, DateTime loadDate, string shipName, string keeper)
        {
            Code = code;
            Amount = amount;
            LoadDate = loadDate;
            ShipName = shipName;
            Keeper = keeper;
        }
    }

    public void execute()
    {
        Console.WriteLine("--------------- TASK 5 ---------------");
        
        LinkedList<CargoItem> items = new LinkedList<CargoItem>();
    
        for (int i = 1; i < 4; i++)
        {
            CargoItem cargoItem = new CargoItem(i, i*100, DateTime.Now, $"Ship {i}", $"Keeper {i}");
            items.AddLast(cargoItem);
        }

        foreach (var item in items)
        {
            Console.WriteLine($"Type Code: {item.Code}, Amount: {item.Amount}, Load Date: {item.LoadDate}, Ship: {item.ShipName}, Keeper: {item.Keeper}");
        }
        
        int totalBatches = items.Count;
        
        Console.WriteLine($"Total stored batches: {totalBatches}. Removing the first batch...\nRemaining batches: {totalBatches - 1}");
        items.RemoveFirst();
        
        foreach (var item in items)
        {
            Console.WriteLine($"Type Code: {item.Code}, Amount: {item.Amount}, Load Date: {item.LoadDate}, Ship: {item.ShipName}, Keeper: {item.Keeper}");
        }
    }
}

public class Task6
{
    private enum CommandType
    {
        LOAD,
        UNLOAD
    }

    private class Command
    {
        public CommandType Action { get; set; }
        public int SampleType { get; set; }
        public int Amount { get; set; }

        public Command(string action, int sampleType, int amount)
        {
            Action = (CommandType)Enum.Parse(typeof(CommandType), action);
            SampleType = sampleType;
            Amount = amount;
        }
    }

    public void execute()
    {
        Console.WriteLine("--------------- TASK 6 ---------------");

        Queue<Command> commandQueue = new Queue<Command>();
        Stack<Command> executedCommands = new Stack<Command>();
        
        commandQueue.Enqueue(new Command("UNLOAD", 1, 564));
        commandQueue.Enqueue(new Command("UNLOAD", 2, 20));
        commandQueue.Enqueue(new Command("LOAD", 3, 100));
        commandQueue.Enqueue(new Command("LOAD", 1, 80));
        
        while (commandQueue.Count > 0)
        {
            Command command = commandQueue.Dequeue();
            Console.WriteLine($"Workers are performing: {command.Action} sample type {command.SampleType}, {command.Amount} units.");
            executedCommands.Push(command);

            Console.Write("Undo last operations? (Y/N): ");
            string response = Console.ReadLine();

            if (response?.ToUpper() == "Y")
            {
                Console.Write("How many operations to undo? ");
                if (int.TryParse(Console.ReadLine(), out int undoCount))
                {
                    for (int i = 0; i < undoCount && executedCommands.Count > 0; i++)
                    {
                        Command undone = executedCommands.Pop();
                        Console.WriteLine($"Sample type {undone.SampleType}, {undone.Amount} units returned.");
                    }
                }
            }
        }
        
        Console.WriteLine("D O N E :-)");
    }
}

public class Task7
{
    private class Package
    {
        public string Type { get; set; }
        public int Size { get; set; }

        public Package(string type, int size)
        {
            Type = type;
            Size = size;
        }
    }
    
    public void execute()
    {
        Console.WriteLine("--------------- TASK 7 ---------------");
        
        List<Package> packages = new List<Package>();
        packages.Add(new Package("Package1", 40));
        packages.Add(new Package("Package2", 200));
        packages.Add(new Package("Packag3e", 13));
        
        Console.Write("Chose a size: ");
        int inputSize = int.Parse(Console.ReadLine());
        
        Console.WriteLine("Packages that have a size smaller than input:");
        foreach (var package in packages)
        {
            if (inputSize < package.Size)
            {
                Console.WriteLine($"package type {package.Type}, package size {package.Size} ");
            }
        }
    }
}