using AB.Logger.Objects;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;

namespace AB.Logger.Test
{
    [TestFixture]
    public class ABLoggerEventsTest
    {
        private ABLoggerEvents loggerevents = null;
        private MongoCollection<LoggerEvents> _loggerEvents = null;

#pragma warning disable
        public ABLoggerEventsTest()
        {
            loggerevents = new ABLoggerEvents(ConfigurationManager.AppSettings["loggerEventsConnectionString"], "username", "ABLoggerEvents.Test", "MainModule", 30);

            MongoServer loggerevents_server = (new MongoClient(ConfigurationManager.AppSettings["loggerEventsConnectionString"])).GetServer();
            MongoDatabase loggerevents_database = loggerevents_server.GetDatabase(MongoUrl.Create(ConfigurationManager.AppSettings["loggerEventsConnectionString"]).DatabaseName);
            _loggerEvents = loggerevents_database.GetCollection<LoggerEvents>(ABLoggerEvents.LoggerEventsCollectionName);
        }

        [Test]
        public void Log1()
        {
            string id = loggerevents.Log(ABLoggerEvents.Level.INFO, "Event1", "test text");

            Assert.That(id, Is.Not.Empty);
        }

        [Test]
        public void LogExpirationDate1()
        {
            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event1", "test text");
            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event1", "test text", (Nullable<DateTime>)null);
            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event1", "test text", DateTime.Now.AddMonths(2));
        }

        [Test]
        public void Remove1()
        {
            string id = loggerevents.Log(ABLoggerEvents.Level.INFO, "Event2", "test text");

            bool actual = loggerevents.Remove(id);

            Assert.IsTrue(actual);
        }

        [Test]
        public void Remove2()
        {
            bool actual = loggerevents.Remove("xxx");

            Assert.IsFalse(actual);
        }

        [Test]
        public void UpdateExpirationDate1()
        {
            string id = loggerevents.Log(ABLoggerEvents.Level.INFO, "Event3", "test text", (Nullable<DateTime>)null);

            bool actual = loggerevents.UpdateExpirationDate(id, DateTime.Now);
            Assert.IsTrue(actual);
        }

        [Test]
        public void UpdateExpirationDate2()
        {
            string id = loggerevents.Log(ABLoggerEvents.Level.INFO, "Event4", "test text", DateTime.Now);

            bool actual = loggerevents.UpdateExpirationDate(id, null);
            Assert.IsTrue(actual);
        }

        [Test]
        public void GetLogs1()
        {
            IEnumerable<LoggerEvents> loggereventsA = loggerevents.GetLogs(r => r.loggerevents_event == "Event5" && r.loggerevents_text == "test text").ToList();
            int loggereventsAc = loggereventsA.Count();

            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now);
            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now);

            List<LoggerEvents> loggereventsB = loggerevents.GetLogs(r => r.loggerevents_event == "Event5" && r.loggerevents_text == "test text").ToList();
            int loggereventsBc = loggereventsB.Count();

            Assert.That(loggereventsBc, Is.GreaterThan(0));

            Assert.That(loggereventsAc + 2, Is.EqualTo(loggereventsBc));
        }

        [Test]
        public void Purge_PurgeFull1()
        {
            _loggerEvents.RemoveAll();

            Assert.That(loggerevents.GetLogs(r => r._idstring != null).Count(), Is.EqualTo(0));

            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now.AddDays(+30));
            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now.AddDays(+30));
            //fake all datetime
            foreach (LoggerEvents log in _loggerEvents.FindAll())
            {
                _loggerEvents.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", log._id),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggerevents_datetime", DateTime.Now.AddDays(-30))
                });
            }

            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now.AddDays(+30));
            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now.AddDays(-10));

            Assert.That(_loggerEvents.Count(), Is.EqualTo(4));

            loggerevents.Purge();

            Assert.That(_loggerEvents.Count(), Is.EqualTo(3));

            loggerevents.PurgeFull(-40);

            Assert.That(_loggerEvents.Count(), Is.EqualTo(3));

            loggerevents.PurgeFull(-30);

            Assert.That(_loggerEvents.Count(), Is.EqualTo(1));
        }

    }
}
