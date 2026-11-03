using AB.Logger.Objects;
#if NETFRAMEWORK
using MongoDB.Driver.Builders;
#else
using MongoDB.Bson;
#endif
using MongoDB.Driver;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;

namespace AB.Logger.Test
{
    [TestFixture]
    public class ABLoggerEventsTest
    {
        private ABLoggerEvents loggerevents = null;

#if NETFRAMEWORK
        private MongoCollection<LoggerEvents> _loggerEvents = null;
#else
        private IMongoCollection<LoggerEvents> _loggerEvents = null;
#endif

#pragma warning disable
        public ABLoggerEventsTest()
        {
#if !NETFRAMEWORK
            File.Copy($"{System.Reflection.Assembly.GetExecutingAssembly().Location}.config", ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath, true);
#endif
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

#if NETFRAMEWORK
            MongoDatabase _database = null;
#else
            IMongoDatabase _database = null;
#endif
            loggerevents = new ABLoggerEvents(ConfigurationManager.AppSettings["loggerEventsConnectionString"], "username", "ABLoggerEvents.Test", "MainModule", 30);

            string mongoConnectionString = ConfigurationManager.AppSettings["loggerEventsConnectionString"];
            string LoggerEventsCollectionName = ABLoggerEvents.LoggerEventsCollectionName;

#if NETFRAMEWORK
            MongoServer server = (new MongoClient(mongoConnectionString)).GetServer();
            MongoDatabase database = server.GetDatabase(MongoUrl.Create(mongoConnectionString).DatabaseName);
            _loggerEvents = database.GetCollection<LoggerEvents>(LoggerEventsCollectionName);
#else
            MongoClient client = new MongoClient(mongoConnectionString);
            _database = client.GetDatabase(MongoUrl.Create(mongoConnectionString).DatabaseName);
            _loggerEvents = _database.GetCollection<LoggerEvents>(LoggerEventsCollectionName);
#endif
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

            Assert.That(actual, Is.EqualTo(true));
        }

        [Test]
        public void Remove2()
        {
            bool actual = loggerevents.Remove("xxx");

            Assert.That(actual, Is.EqualTo(false));
        }

        [Test]
        public void UpdateExpirationDate1()
        {
            string id = loggerevents.Log(ABLoggerEvents.Level.INFO, "Event3", "test text", (Nullable<DateTime>)null);

            bool actual = loggerevents.UpdateExpirationDate(id, DateTime.Now);
            Assert.That(actual, Is.EqualTo(true));
        }

        [Test]
        public void UpdateExpirationDate2()
        {
            string id = loggerevents.Log(ABLoggerEvents.Level.INFO, "Event4", "test text", DateTime.Now);

            bool actual = loggerevents.UpdateExpirationDate(id, null);
            Assert.That(actual, Is.EqualTo(true));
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
#if NETFRAMEWORK
            _loggerEvents.RemoveAll();
#else
            _loggerEvents.DeleteMany(FilterDefinition<LoggerEvents>.Empty);
#endif

            Assert.That(loggerevents.GetLogs(r => r._idstring != null).Count(), Is.EqualTo(0));

            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now.AddDays(+30));
            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now.AddDays(+30));

            //fake all datetime
#if NETFRAMEWORK
            foreach (LoggerEvents log in _loggerEvents.FindAll())
            {
                _loggerEvents.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", log._id),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggerevents_datetime", DateTime.Now.AddDays(-30))
                });
            }
#else
            List<LoggerEvents> allLogs = _loggerEvents.Find(Builders<LoggerEvents>.Filter.Empty).ToList();
            foreach (LoggerEvents log in allLogs)
            {
                FilterDefinition<LoggerEvents> filter = Builders<LoggerEvents>.Filter.Eq("_id", log._id);
                UpdateDefinition<LoggerEvents> update = Builders<LoggerEvents>.Update.Set("loggerevents_datetime", DateTime.Now.AddDays(-30));
                _loggerEvents.FindOneAndUpdate(
                    filter,
                    update,
                    new FindOneAndUpdateOptions<LoggerEvents>
                    {
                        ReturnDocument = ReturnDocument.After
                    });
            }
#endif

            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now.AddDays(+30));
            loggerevents.Log(ABLoggerEvents.Level.INFO, "Event5", "test text", DateTime.Now.AddDays(-10));

#if NETFRAMEWORK
            Assert.That(_loggerEvents.Count(), Is.EqualTo(4));
#else
            Assert.That(_loggerEvents.EstimatedDocumentCount(), Is.EqualTo(4));
#endif

            loggerevents.Purge();

#if NETFRAMEWORK
            Assert.That(_loggerEvents.Count(), Is.EqualTo(3));
#else
            Assert.That(_loggerEvents.EstimatedDocumentCount(), Is.EqualTo(3));
#endif

            loggerevents.PurgeFull(-40);

#if NETFRAMEWORK
            Assert.That(_loggerEvents.Count(), Is.EqualTo(3));
#else
            Assert.That(_loggerEvents.EstimatedDocumentCount(), Is.EqualTo(3));
#endif

            loggerevents.PurgeFull(-10);

#if NETFRAMEWORK
            Assert.That(_loggerEvents.Count(), Is.EqualTo(1));
#else
            Assert.That(_loggerEvents.EstimatedDocumentCount(), Is.EqualTo(1));
#endif
        }

    }
}
