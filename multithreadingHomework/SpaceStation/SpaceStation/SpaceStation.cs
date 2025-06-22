using System;
using System.Diagnostics;
using System.Globalization;

namespace SpaceStation;


public class SpaceStation
{
    private  object lockObj = new object();
    private Queue<string> _messageQueue;
    private Queue<string> _repairQueue;
    private Random random = new Random();

    public SpaceStation(Queue<string> messageQueue, Queue<string> repairQueue) {
        _messageQueue = messageQueue;
        _repairQueue = repairQueue;
    }

     public void ReceiveMessages(string[] incomingMessages)
    {
        
        foreach (var message in incomingMessages)
        {
            lock (lockObj)
            {
                _messageQueue.Enqueue(message);
                Console.WriteLine("Adding message: " + message);
                Thread.Sleep(SpaceStationConstants.ReceiveMessagesDelay);
            }
        }      
    }

    public void ProcessMessages(string[] incomingMessages)
    {
        
        while(_messageQueue.Count > 0)
        {
            lock (lockObj)
            {
                string message = _messageQueue.Dequeue();
                Console.WriteLine("Processing message: " + message);
                Thread.Sleep(SpaceStationConstants.ProcessMessagesDelay);
            }
        }
        
    }

    public void ReceiveRepairRequests()
    {
        RepairTypes[] repairTypes = (RepairTypes[])Enum.GetValues(typeof(RepairTypes));

        for (int i = 0; i < SpaceStationConstants.RepairRequests; i++)
        {
            var repairType = repairTypes[random.Next(repairTypes.Length)];
            lock (lockObj)
            {
                _repairQueue.Enqueue(repairType.ToString());
                Console.WriteLine("Repair type message is equeueing! " + repairType.ToString());

                int delay = random.Next(SpaceStationConstants.MinRepairRequestDelay, SpaceStationConstants.MaxRepairRequestDelay);
                Thread.Sleep(delay);
            }
        }
    }

    public void EngineerWork()
    {
        while (true)
        {
            string task = null;

            lock (lockObj)
            {
                if (_repairQueue.Count > 0)
                    task = _repairQueue.Dequeue();
                else
                    break;
            }

            if (task != null)
            {
                Console.WriteLine($"Engineer {Thread.CurrentThread.Name} is repairing: {task}");

                int delay = random.Next(SpaceStationConstants.MinRepairTime, SpaceStationConstants.MaxRepairTime);
                Thread.Sleep(delay);
            }
        }
    }

}