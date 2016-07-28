using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;

namespace AB.Logger.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            LogTestTime();

            Console.ReadKey();
        }

        private static void LogTestTime()
        {
            Stopwatch sw = null;

            ABLoggerEvents eventslogger = new ABLoggerEvents(ConfigurationManager.AppSettings["loggerEventsConnectionString"], "username", "ABLoggerEvents.SpeedTest", "MainModule");
            
            string text = RandomString(100);
            string _id = "";

            sw = Stopwatch.StartNew();
            for (int i = 0; i < 10; i++)
                _id = eventslogger.Log(ABLoggerEvents.Level.INFO, "events", text, (Nullable<DateTime>)null);
            sw.Stop();
            Console.WriteLine("Log: {0}ms", sw.Elapsed.TotalMilliseconds / 10);
        }

        static Random rnd = new Random();
        private static string RandomString(int size)
        {
            StringBuilder builder = new StringBuilder();
            char ch;
            for (int i = 0; i < size; i++)
            {
                ch = Convert.ToChar(Convert.ToInt32(Math.Floor(26 * rnd.NextDouble() + 65)));
                builder.Append(ch);
            }
            return builder.ToString();
        }
    }
}
