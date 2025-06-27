using System.Reflection;
using System.Timers;

namespace Multithreading
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!\n");
         /*
           #region thread basics
           //current thread_
           //an OO wrapper around a given path of execution
           //can create, suspend, stop , destroy threads

           //Sleep(), Abort(), Join(), Interrupt(), Start() etc.

           // Obtain and name the current thread.
           Thread currThread = Thread.CurrentThread;
           currThread.Name = "ThePrimaryThread";

           Console.WriteLine("ID of current thread: {0}", currThread.ManagedThreadId);
           //should probably set the name so it wont be empty
           Console.WriteLine("Thread Name: {0}", currThread.Name);
           Console.WriteLine("Has thread started?: {0}", currThread.IsAlive);
           //priority is only a hint to .NEt core runtime
           //if scheduler is preoccopied with a task it wont care
           Console.WriteLine("Priority Level: {0}", currThread.Priority);

           Console.WriteLine("Thread State: {0}", currThread.ThreadState);
           #endregion

           #region Thread join
           Console.WriteLine();

           Thread thread = new Thread(PrintNumbers);
           thread.Name = "PrintNumbersThread";

           thread.Start();

           Console.WriteLine("Main thread before join");
           thread.Join(); 


           Console.WriteLine("Main thread after join");

           #endregion
         *//*
           #region concurrency  - shared resource: console

           Thread t1 = new Thread(PrintNumbers) { Name = "thread1" };
           Thread t2 = new Thread(PrintNumbers) { Name = "thread2" };

           t1.Start();
           t2.Start();

           //with lock
           LockedPrinter lockedPrinter = new LockedPrinter();

           Thread t3 = new Thread(lockedPrinter.PrintNumbers) { Name = "thread3" };
           Thread t4 = new Thread(lockedPrinter.PrintNumbers) { Name = "thread4" };

           t3.Start();
           t4.Start();

            int intVal = 5;
            object myLockToken = new();
            lock (myLockToken)
            {
                intVal++;
            }
            //can just do:
            intVal = Interlocked.Increment(ref intVal);

            //#endregion
            
                #region ThreadPool
                Console.WriteLine("\nThreadPool");

                //the runtime thread pool
                //there's a cost to starting a new thread => more efficent wtih tp
                //tp holds onto created but inactive threads until needed
                //ThreadPool class to interact with it
                //Waitcallback delegate - one object parameter + void signature
                //WaitCallback workItem = new WaitCallback(PrintNumbersThreadPool);

                // Queue the method 5 times.
                for (int i = 0; i < 5; i++)
                {
                    ThreadPool.QueueUserWorkItem(PrintNumbersThreadPool);
                }
                Console.WriteLine("All tasks queued");

                //using thread pool: tp manages thread efficiently : minimizes the amount of thread that need to be
                //created/started/stopped
                //you can just focus on business logic, don't need to deal with threading infrastructure
                //<-> manual thread management: more control : priority, discover by name, abort etc.

                #endregion
            */
                #region timer callbacks
                //need to call a specific method during intervals of time
                //eg display current time
                //System.Threading.Timer type + TimerCallback delegate

                // Create the delegate for the Timer type.
                TimerCallback printTimeTimer = new TimerCallback(PrintTime);
                // Establish timer settings.
                System.Threading.Timer timer = new System.Threading.Timer(
                     printTimeTimer, // The TimerCallback delegate object.
                     null, // Any info to pass into the called method (null for no info).
                     0, // Amount of time to wait before starting (in milliseconds).
                     1000); // Interval of time between calls (in milliseconds).
                Console.WriteLine("Hit Enter key to terminate...");
                Console.ReadLine();

                //version 2
                System.Timers.Timer timerV2 = new System.Timers.Timer(1000);
                timerV2.Elapsed += PrintTimeV2;
                timerV2.Enabled = true;

                #endregion


                #region exercise

                MultithreadExercise.ExecuteTasks();

                #endregion
    
        }


        public static void PrintNumbers()
        {
            Console.WriteLine("-> {0} is executing PrintNumbers()", Thread.CurrentThread.Name);

            // Print out numbers.
            for (int i = 0; i < 5; i++)
            {
                // Put thread to sleep for a random amount of time.
                Random r = new Random();
                Thread.Sleep(1000 * r.Next(3));
                Console.Write("{0}, ", i);
            }
            Console.WriteLine();
        }

        static void PrintTime(object state)
        {
            Console.WriteLine("Time is: {0}", DateTime.Now.ToLongTimeString());
        }
        static void PrintNumbersThreadPool(object state)
        {
            PrintNumbers();
        }

        static void PrintTimeV2(object state, ElapsedEventArgs e)
        {
            Console.WriteLine("Time is: {0}", DateTime.Now.ToLongTimeString());
        }
    }

    public class LockedPrinter
    {
        // Lock token.
        private object threadLock = new object();
        public void PrintNumbers()
        {
            // Use the lock token.
            //threads are competing for the console 
            lock (threadLock)
            {
                // Display Thread info.
                Console.WriteLine("-> {0} is executing PrintNumbers()", Thread.CurrentThread.Name);

                // Print out numbers. 
                Console.Write("Your numbers: ");
                for (int i = 0; i < 5; i++)
                {
                    Random r = new Random();
                    Thread.Sleep(1000 * r.Next(5));
                    Console.Write("{0}, ", i);
                }
                Console.WriteLine();
            }
        }

        public void PrintNumbersWithMonitor()
        {
            //can have more control over monitor > lock
            //usally can just use lock
            Monitor.Enter(threadLock);
            try
            {
                // Display Thread info.
                Console.WriteLine("-> {0} is executing PrintNumbers()",
                Thread.CurrentThread.Name);
                // Print out numbers.
                Console.Write("Your numbers: ");
                for (int i = 0; i < 10; i++)
                {
                    Random r = new Random();
                    Thread.Sleep(1000 * r.Next(5));
                    Console.Write("{0}, ", i);
                }
                Console.WriteLine();
            }
            finally
            {
                Monitor.Exit(threadLock);
            }
        }
    }
}