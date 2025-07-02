using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events_Delegates_exercise 
{
    public class LoggingEventArgs : EventArgs
    {
        public string Message { get; }

        public LoggingEventArgs(string message)
        {
            Message = message;
        }
    }
    
    internal class LoggingMicrosoft
    {
        public event EventHandler<LoggingEventArgs> LogEvent;
        public event EventHandler<LoggingEventArgs> FileEvent;
        
        public void LogMessage(string message)
        {
            LogEvent?.Invoke(this, new LoggingEventArgs(message));
        }
        
        public void FileMessage(string message)
        {
            FileEvent?.Invoke(this, new LoggingEventArgs(message));
        }
    }
}
