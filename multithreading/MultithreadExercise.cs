using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace Multithreading
{
    public static class MultithreadExercise
    {
        private static Random random = new Random();
        private static object lockObj = new object();
        private static System.Timers.Timer timer = new System.Timers.Timer(5000);
        //private static Semaphore semaphore = new Semaphore(2, 2);
        
        public static void ExecuteTasks()
        {
            //Task 1: create 3 astronauts on 3 thread, assign them different jobs
            /*
            Thread threadBob = new Thread(CheckSensors) { Name = "Bob"};
            Thread threadJack = new Thread(MonitorOxygenLevels) { Name = "Jack"};
            Thread threadFred = new Thread(CommunicationCheck) { Name = "Fred"};
            Thread threadMike = new Thread(RunDiagnostics) { Name = "Mike"};
            
            Thread threadBobSibling = new Thread(CheckSensors) { Name = "BobSibling"};
            
            threadBob.Start();    
            threadJack.Start();
            threadFred.Start();
            threadMike.Start();
            threadBobSibling.Start();
            */
            
            ThreadPool.QueueUserWorkItem(_ => CheckSensors());
            ThreadPool.QueueUserWorkItem(_ => MonitorOxygenLevels());
            ThreadPool.QueueUserWorkItem(_ => CommunicationCheck());
            ThreadPool.QueueUserWorkItem(_ => RunDiagnostics());
            
            timer.Elapsed += (sender, e) => RunDiagnostics();
            timer.Enabled = true;

            Console.ReadLine();
            
        }

        static void CheckSensors()
        {
            lock (lockObj)
            {
                Console.WriteLine("Checking sensors");
                //TODO: simulate work by waiting for 2 seconds
                Thread.Sleep(2000);
                Console.WriteLine("Sensors are OK");
            }
        }

        static void MonitorOxygenLevels()
        {
            Console.WriteLine("Monitoring oxygen levels");
            //TODO: simulate work by waiting for a random number of seconds (1-3)
            Thread.Sleep(1000 * random.Next(3));
            Console.WriteLine("Oxygen levels are OK");
        }

        static void CommunicationCheck()
        {
            Console.WriteLine("Checking communication");
            // TODO: Simulate work by waiting for 2 seconds
            Thread.Sleep(2000 );
            Console.WriteLine("Communication signals are OK");
        }
        
        static void RunDiagnostics()
        {
            Console.WriteLine("Running diagnostics");
        }
    }

    //upgrade task2 : use a lock + create a new astronaut thread that wants to work on the same things as Bob

    //upgrade task3: timer : every 5 seconds it runs diagnostics

    //upgrade task4: 
        //upgrade the lock so astronauts can do every task
        //use a new Semaphore(2,2) for this
        //you'll have to use  try/finally for this
        //use the semaphore's WaitOne() method before entring the task
        //use the semaphore's Release() method in the finally block to make sure we release it

    //upgrade task5: instead of creating your own threads, use the ThreadPool
}

