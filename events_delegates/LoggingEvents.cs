using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events_Delegates_exercise
{
    internal class LoggingEvents
    {
        public delegate void LoggerEvents(string message);
        
        public event LoggerEvents LoggerEvent;
        public event LoggerEvents FileEvent;

        public void LogMessage(string message)
        {
            LoggerEvent?.Invoke(message);
        }

        public void FileMessage(string message)
        {
            FileEvent?.Invoke(message);
        }
        
    }
}
