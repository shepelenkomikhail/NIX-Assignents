using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Events_Delegates_exercise
{
    internal class LoggingSystem
    {
        //1) define delegate LogHandler
        //returns void, takes string message as input parameter
        public delegate void LogHandler(string message);
        
        //2) define member variable to this delegate
        //should be private of type: LogHandler
        private LogHandler handler;

        //3) registration function for the caller
        //called RegisterWithLogHandler
        //returns void, input parameter of type LogHandler
        public void RegisterWithLogHandler(LogHandler handler)
        {
            this.handler += handler;
        }
        
        //4) function to unsubscribe
        //called UnRegisterWithLogHandler
        //returns void, input parameter of type LogHandler
        public void UnRegisterWithLogHandler(LogHandler handler)
        {
            this.handler -= handler;
        }

        //method that needs looging
        public void DoSomething(string thing)
        {
            string logMessage = $"I did the following: {thing}";
            //5) call the private logHandler from step 2) and give it the logMessage
            handler(logMessage);
        }
    }
}
