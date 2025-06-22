namespace SpaceStation;

class Program
{
    static void Main(string[] args)
    {
        Queue<string> messageQueue = new Queue<string>();
        string[] incomingMessages = { "Attention!", "Danger!", "Everything is altight!" };

        SpaceStation spaceStation = new SpaceStation(messageQueue);

        Thread receiverThread = new Thread(() => spaceStation.ReceiveMessages(incomingMessages));
        Thread processorThread = new Thread(() => spaceStation.ProcessMessages(incomingMessages));

        receiverThread.Start();
        processorThread.Start();

        receiverThread.Join();
        processorThread.Join();
    }
}