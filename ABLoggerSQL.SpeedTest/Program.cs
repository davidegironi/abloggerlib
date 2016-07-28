using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Text;
using AB.Logger.Objects;

namespace AB.Logger.Test
{
    class Program
    {
        static void Main(string[] args)
        {
            //PopulateDB(); //run once

            LogTimeTest();
            GetLogsTimeTest();
            UpdateExpirationDateTimeTest();
            RemoveTimeTest();

            Console.ReadKey();
        }

        private static void LogTimeTest()
        {
            Stopwatch sw = null;

            ABLoggerSQL sqllogger = new ABLoggerSQL(ConfigurationManager.AppSettings["loggerSQLConnectionString"], "username", "ABLoggerSQL.SpeedTest", "MainModule", "database");

            string whereid = "s=\"111\"";
            string freezequery = RandomString(100);
            string query = RandomString(10);
            string freezeentity = "";
            string text = RandomString(50);
            string _id = "";

            sw = Stopwatch.StartNew();
            for (int i = 0; i < 10; i++)
                _id = sqllogger.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, freezequery, query, freezeentity, text, (Nullable<DateTime>)null);
            sw.Stop();
            Console.WriteLine("Insert with whereid: {0}ms", sw.Elapsed.TotalMilliseconds / 10);

            sw = Stopwatch.StartNew();
            for (int i = 0; i < 10; i++)
                _id = sqllogger.Log(ABLoggerSQL.Action.UPDATE, "table01", null, freezequery, query, freezeentity, text, (Nullable<DateTime>)null);
            sw.Stop();
            Console.WriteLine("Insert without whereid: {0}ms", sw.Elapsed.TotalMilliseconds / 10);

            List<LoggerSQL> logs = sqllogger.GetLogs(r => r.loggersql_whereid == null).ToList();
            sw = Stopwatch.StartNew();
            foreach (LoggerSQL log in logs)
                sqllogger.Remove(log._idstring);
            sw.Stop();
        }

        private static void GetLogsTimeTest()
        {
            Stopwatch sw = null;

            ABLoggerSQL sqllogger = new ABLoggerSQL(ConfigurationManager.AppSettings["LoggerSQLMongoConnectionString"], ConfigurationManager.AppSettings["LoggerSQLMongoDatabase"]);

            string whereid = "s=\"111\"";

            List<LoggerSQL> logs = null;

            sw = Stopwatch.StartNew();
            for (int i = 0; i < 10; i++)
                logs = sqllogger.GetLogs("database", "table01", whereid).ToList();
            sw.Stop();
            Console.WriteLine("Get " + logs.Count() + " logs for database/table by whereid: {0}ms", sw.Elapsed.TotalMilliseconds / 10);
        }

        private static void UpdateExpirationDateTimeTest()
        {
            Stopwatch sw = null;

            ABLoggerSQL sqllogger = new ABLoggerSQL(ConfigurationManager.AppSettings["LoggerSQLMongoConnectionString"], ConfigurationManager.AppSettings["LoggerSQLMongoDatabase"]);

            string whereid = "s=\"111\"";

            List<LoggerSQL> logs = sqllogger.GetLogs("database", "table01", whereid).ToList();

            sw = Stopwatch.StartNew();
            foreach(LoggerSQL log in logs)
                sqllogger.UpdateExpirationDate(log._idstring, DateTime.Now.AddMonths(-1));
            sw.Stop();
            Console.WriteLine("Update expiration date for database/table by whereid: {0}ms", sw.Elapsed.TotalMilliseconds / logs.Count());
        }

        private static void RemoveTimeTest()
        {
            Stopwatch sw = null;

            ABLoggerSQL sqllogger = new ABLoggerSQL(ConfigurationManager.AppSettings["LoggerSQLMongoConnectionString"], ConfigurationManager.AppSettings["LoggerSQLMongoDatabase"]);

            string whereid = "s=\"111\"";

            List<LoggerSQL> logs = sqllogger.GetLogs("database", "table01", whereid).ToList();

            sw = Stopwatch.StartNew();
            foreach (LoggerSQL log in logs)
                sqllogger.Remove(log._idstring);
            sw.Stop();
            Console.WriteLine("Remove for database/table by whereid: {0}ms", sw.Elapsed.TotalMilliseconds / logs.Count());
        }

        private static void PopulateDB()
        {
            int max_aircraft = 50;
            int max_days = 365 * 5;
            int max_logperaircraftperday = 1000;
            //estaimate size
            //documentsize = 500kb per document
            //documentsize * max_logperaircraftperday * max_aircraft * max_days / (1024*1024*1024) = xx Gb
            long totrecord = max_aircraft * max_days * max_logperaircraftperday;
            int whereidstats = (int)(totrecord / 10); //the search for the record should return almost 10 documents

            ABLoggerSQL sqllogger = new ABLoggerSQL(ConfigurationManager.AppSettings["loggerSQLConnectionString"], "user", "database", "app", "module");

            List<string> tablesL = new List<string>()
                {"table01",
                 "table02",
                 "table03",
                 "table04",
                 "table05",
                 "table06",
                 "table07",
                 "table08"};

            //loop days
            for (int days = 0; days < max_days; days++)
            {
                //loop aircraft
                for (int aircraft = 0; aircraft < max_aircraft; aircraft++)
                {
                    //loop logs
                    for (int logperaircraftperday = 0; logperaircraftperday < max_logperaircraftperday; logperaircraftperday++)
                    {
                        //random select a table
                        int r = rnd.Next(tablesL.Count);
                        string table = (string)tablesL[r];

                        string whereid = "s=\""+rnd.Next(whereidstats).ToString()+"\"";
                        //select random exipration date for 50% of logs
                        if (rnd.Next(2) == 0)
                            sqllogger.Log(ABLoggerSQL.Action.UPDATE, table, whereid, RandomString(100), RandomString(10), "", RandomString(50), (Nullable<DateTime>)null);
                        else
                            sqllogger.Log(ABLoggerSQL.Action.UPDATE, table, whereid, RandomString(100), RandomString(10), "", RandomString(50), DateTime.Now.AddDays(-days));
                    }
                }

                Console.WriteLine("processing day " + days + "/" + max_days);
            }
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
