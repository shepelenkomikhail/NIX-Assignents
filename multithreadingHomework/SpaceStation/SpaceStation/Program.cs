namespace SpaceStation;

class Program
{
    static void Main(string[] args)
    {
        Queue<string> messageQueue = new Queue<string>();
        Queue<string> repairQueue = new Queue<string>();

        string[] incomingMessages = { "Attention!", "Danger!", "Everything is altight!" };

        SpaceStation spaceStation = new SpaceStation(messageQueue, repairQueue);

        Thread receiverThread = new Thread(() => spaceStation.ReceiveMessages(incomingMessages));
        Thread processorThread = new Thread(() => spaceStation.ProcessMessages(incomingMessages));


        receiverThread.Start();
        processorThread.Start();

        receiverThread.Join();
        processorThread.Join();

        Console.WriteLine("Starting repairing system...");
        Thread requestThread = new Thread(() => spaceStation.ReceiveRepairRequests());

        requestThread.Start(); 
        requestThread.Join();

        Thread worker1 = new Thread(spaceStation.EngineerWork);
        worker1.Name = SpaceStationConstants.EngineerJane;

        Thread worker2 = new Thread(spaceStation.EngineerWork);
        worker2.Name = SpaceStationConstants.EngineerJack;

        Thread worker3 = new Thread(spaceStation.EngineerWork);
        worker3.Name = SpaceStationConstants.EngineerJames;

        worker1.Start();
        worker2.Start();
        worker3.Start();

        worker1.Join();
        worker2.Join();
        worker3.Join();
    }
}