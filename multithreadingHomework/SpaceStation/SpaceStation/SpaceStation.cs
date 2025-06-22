using System.Diagnostics;

namespace SpaceStation;


public class SpaceStation
{
    private  object lockObj = new object();
    private Queue<string> _messageQueue;

    public SpaceStation(Queue<string> messageQueue) {
        _messageQueue = messageQueue;
    }

     public void ReceiveMessages(string[] incomingMessages)
    {
        lock (lockObj)
        {
            foreach (var message in incomingMessages)
            {
                _messageQueue.Enqueue(message);
                Console.WriteLine("Adding message: " + message);
            }
        }
    }

    public void ProcessMessages(string[] incomingMessages)
    {
        lock (lockObj)
        {
            while(_messageQueue.Count > 0)
            {
                string message = _messageQueue.Dequeue();
                Console.WriteLine("Processing message: " + message);
                Thread.Sleep(SpaceStationConstants.ProcessMessagesDelay);
            }
        }
    }
}