namespace Events_Delegates_exercise
{
    internal class Program
    {
        static void ConsoleLogger(string message)
        {
            Console.WriteLine($"Log to console Log: {message}");
        }
        static void FileLogger(string message)
        {
            File.AppendAllText("file_logs.txt", $"[File Log]: {message}\n");
            //bin/debug/net8.0
            //File.AppendAllText($"..\\..\\..\\file_logs.txt", $"[File Log]: {message}\n");
        }

        static void Main(string[] args)
        {
            #region LoggingSystem

            LoggingSystem logger = new LoggingSystem();

            //1) register for logging with the ConsoleLogger
            logger.RegisterWithLogHandler(ConsoleLogger);
            
            //2) also register file logger
            logger.RegisterWithLogHandler(FileLogger);

            //do something
            logger.DoSomething("finished the logger!");

            //3) do something you like
            logger.DoSomething("doing smth I like");

            //4) unsubscribe from console logging (secrets only go in the file)
            logger.UnRegisterWithLogHandler(ConsoleLogger);
            
            //5) do something secret
            logger.DoSomething("doing smth secret");
            logger.UnRegisterWithLogHandler(FileLogger);

            //=> check secret thing is in file, but wasn't on console

            #endregion

            #region LoggingEvents
            
            LoggingEvents loggingEvents = new LoggingEvents();
            
            loggingEvents.LoggerEvent += ConsoleLogger;
            loggingEvents.LoggerEvent += FileLogger;
            
            loggingEvents.LogMessage("Message one");
            
            #endregion

            #region LoggingMicrosoft

            #endregion
        }
    }
}
