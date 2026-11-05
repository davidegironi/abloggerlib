#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Logger.Objects;
using MongoDB.Bson;
using MongoDB.Driver;
#if NETFRAMEWORK
using MongoDB.Driver.Builders;
#endif
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace AB.Logger
{
    public class ABLoggerEvents
    {
        /// <summary>
        /// Logger levels
        /// </summary>
        public enum Level { TRACE, DEBUG, INFO, WARNING, ERROR };

        /// <summary>
        /// Default Mongo collection name
        /// </summary>
        public const string LoggerEventsCollectionName = "log_loggerevents";

        /// <summary>
        /// Mongo database
        /// </summary>
#if NETFRAMEWORK
        private MongoDatabase _database = null;
#else
        private IMongoDatabase _database = null;
#endif

        /// <summary>
        /// Mongo collection for the logger
        /// </summary>
#if NETFRAMEWORK
        private MongoCollection<LoggerEvents> _loggerEvents = null;
#else
        private IMongoCollection<LoggerEvents> _loggerEvents = null;
#endif

        /// <summary>
        /// Get or Set Application name to log
        /// </summary>
        public string Application { get; set; }

        /// <summary>
        /// Get or Set Application Module name to log
        /// </summary>
        public string Module { get; set; }

        /// <summary>
        /// Get or Set Username to log
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Get or Set expiration days for log
        /// </summary>
        public Nullable<int> ExpirationDays { get; set; }

        /// <summary>
        /// Default expiration days
        /// </summary>
        public const int DefaultExpirationDays = 180;

        /// <summary>
        /// Set default properties
        /// </summary>
        private void SetDefaultProperties()
        {
            Application = null;
            Module = null;
            Username = null;
            ExpirationDays = DefaultExpirationDays;
        }

        /// <summary>
        /// Initialize the Event Logger
        /// </summary>
        /// <param name="mongoConnectionString"></param>
#pragma warning disable
        public ABLoggerEvents(string mongoConnectionString)
        {
#if NETFRAMEWORK
            try
            {
                MongoServer server = (new MongoClient(mongoConnectionString)).GetServer();
                _database = server.GetDatabase(MongoUrl.Create(mongoConnectionString).DatabaseName);
                _loggerEvents = _database.GetCollection<LoggerEvents>(LoggerEventsCollectionName);
                //create indexes
                if (!_loggerEvents.IndexExists("loggerevents_datetime"))
                    _loggerEvents.CreateIndex("loggerevents_datetime");
                if (!_loggerEvents.IndexExists("loggerevents_expirationdate"))
                    _loggerEvents.CreateIndex("loggerevents_expirationdate");
            }
            catch { }
#else
            MongoClient client = new MongoClient(mongoConnectionString);
            _database = client.GetDatabase(MongoUrl.Create(mongoConnectionString).DatabaseName);
            _loggerEvents = _database.GetCollection<LoggerEvents>(LoggerEventsCollectionName);
            //create indexes
            if (!_loggerEvents.Indexes.List().ToList().Any(index => index["key"].AsBsonDocument.Elements.Any(element => element.Name == "loggerevents_datetime")))
                _loggerEvents.Indexes.CreateOne(new CreateIndexModel<LoggerEvents>(Builders<LoggerEvents>.IndexKeys.Ascending("loggerevents_datetime"), new CreateIndexOptions { Unique = false }));
            if (!_loggerEvents.Indexes.List().ToList().Any(index => index["key"].AsBsonDocument.Elements.Any(element => element.Name == "loggerevents_expirationdate")))
                _loggerEvents.Indexes.CreateOne(new CreateIndexModel<LoggerEvents>(Builders<LoggerEvents>.IndexKeys.Ascending("loggerevents_expirationdate"), new CreateIndexOptions { Unique = false }));
#endif

            SetDefaultProperties();
        }

        /// <summary>
        /// Initialize the Event Logger, set the default Username
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        public ABLoggerEvents(string mongoConnectionString, string username)
            : this(mongoConnectionString)
        {
            Username = username;
        }

        /// <summary>
        /// Initialize the Event Logger, set the default Username and Application
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        public ABLoggerEvents(string mongoConnectionString, string username, string application)
            : this(mongoConnectionString, username)
        {
            Application = application;
        }

        /// <summary>
        /// Initialize the Event Logger, set the default Username, Application and Module
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        public ABLoggerEvents(string mongoConnectionString, string username, string application, string module)
            : this(mongoConnectionString, username, application)
        {
            Module = module;
        }

        /// <summary>
        /// Initialize the Event Logger, set the default Username, Application, Module and ExpirationDays
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="expirationdays"></param>
        public ABLoggerEvents(string mongoConnectionString, string username, string application, string module, Nullable<int> expirationdays)
            : this(mongoConnectionString, username, application, module)
        {
            ExpirationDays = expirationdays;
        }

        /// <summary>
        /// Log an event
        /// </summary>
        /// <param name="level"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="eventname"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Level level, string username, string application, string module, string eventname, string text, Nullable<DateTime> expirationdate)
        {
            string ret = null;

            if (_loggerEvents == null)
                return ret;

            if (username != null && username.Trim().CompareTo("") == 0 ||
                application != null && application.Trim().CompareTo("") == 0 ||
                module != null && module.Trim().CompareTo("") == 0 ||
                eventname != null && eventname.Trim().CompareTo("") == 0)
                return ret;

            try
            {
                LoggerEvents log = new LoggerEvents();
                log.loggerevents_application = application;
                log.loggerevents_module = module;
                log.loggerevents_event = eventname;
                log.loggerevents_level = level.ToString();
                log.loggerevents_text = text;
                log.loggerevents_username = username;
                log.loggerevents_datetime = DateTime.UtcNow;
                log.loggerevents_expirationdate = expirationdate;
#if NETFRAMEWORK
                _loggerEvents.Save(log);
#else
                IMongoCollection<LoggerEvents> typedCollection = _database.GetCollection<LoggerEvents>(LoggerEventsCollectionName);
                typedCollection.InsertOne(log);
#endif

                ret = log._id.ToString();
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Log an event, using default Username
        /// </summary>
        /// <param name="level"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="eventevent"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Level level, string application, string module, string eventevent, string text, Nullable<DateTime> expirationdate)
        {
            return Log(level, Username, application, module, eventevent, text, expirationdate);
        }

        /// <summary>
        /// Log an event, using default Username and Application
        /// </summary>
        /// <param name="level"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="eventevent"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Log(Level level, string application, string module, string eventevent, string text)
        {
            return Log(level, Username, application, module, eventevent, text, (ExpirationDays == null ? (Nullable<DateTime>)null : DateTime.Now.AddDays((int)ExpirationDays)));
        }

        /// <summary>
        /// Log an event, using default Username and Application
        /// </summary>
        /// <param name="level"></param>
        /// <param name="module"></param>
        /// <param name="eventevent"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Level level, string module, string eventevent, string text, Nullable<DateTime> expirationdate)
        {
            return Log(level, Username, Application, module, eventevent, text, expirationdate);
        }

        /// <summary>
        /// Log an event, using default Username and Application and ExpirationDays
        /// </summary>
        /// <param name="level"></param>
        /// <param name="module"></param>
        /// <param name="eventevent"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Log(Level level, string module, string eventevent, string text)
        {
            return Log(level, Username, Application, module, eventevent, text, (ExpirationDays == null ? (Nullable<DateTime>)null : DateTime.Now.AddDays((int)ExpirationDays)));
        }

        /// <summary>
        /// Log an event, using default Username, Application and Module
        /// </summary>
        /// <param name="level"></param>
        /// <param name="eventevent"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Level level, string eventevent, string text, Nullable<DateTime> expirationdate)
        {
            return Log(level, Username, Application, Module, eventevent, text, expirationdate);
        }

        /// <summary>
        /// Log an event, using default Username, Application, Module and ExpirationDays
        /// </summary>
        /// <param name="level"></param>
        /// <param name="eventevent"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Log(Level level, string eventevent, string text)
        {
            return Log(level, Username, Application, Module, eventevent, text, (ExpirationDays == null ? (Nullable<DateTime>)null : DateTime.Now.AddDays((int)ExpirationDays)));
        }

        /// <summary>
        /// Get logged Events that matches selected criteria
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public IEnumerable<LoggerEvents> GetLogs(Expression<Func<LoggerEvents, bool>> criteria)
        {
            IEnumerable<LoggerEvents> ret = Enumerable.Empty<LoggerEvents>();

            if (_loggerEvents == null)
                return ret;

            try
            {
#if NETFRAMEWORK
                MongoCursor<LoggerEvents> loggereventst = _loggerEvents.Find(BuildLegacyQuery(criteria.Body, criteria.Parameters[0])).SetSortOrder(SortBy.Ascending("loggerevents_datetime"));
                ret = loggereventst.ToList<LoggerEvents>();
#else
                IMongoCollection<LoggerEvents> collection = _loggerEvents as IMongoCollection<LoggerEvents>;
                ret = collection.Find(criteria)
                                .SortBy(r => r.loggerevents_datetime)
                                .ToList();
#endif

                ret.ToList().ForEach(r => r._idstring = r._id.ToString());
            }
            catch { }

            return ret;
        }

#if NETFRAMEWORK
        private static IMongoQuery BuildLegacyQuery(Expression expression, ParameterExpression parameter)
        {
            BinaryExpression binaryExpression = expression as BinaryExpression;
            if (binaryExpression != null && binaryExpression.NodeType == ExpressionType.AndAlso)
            {
                return Query.And(
                    BuildLegacyQuery(binaryExpression.Left, parameter),
                    BuildLegacyQuery(binaryExpression.Right, parameter));
            }

            return Query<LoggerEvents>.Where(Expression.Lambda<Func<LoggerEvents, bool>>(expression, parameter));
        }
#endif

        /// <summary>
        /// Remove the selected log
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(string id)
        {
            bool ret = false;

            if (_loggerEvents == null)
                return ret;

            if (id.Trim().CompareTo("") == 0)
                return ret;

            try
            {
#if NETFRAMEWORK
                _loggerEvents.Remove(Query.EQ("_id", new ObjectId(id)));

#else
                FilterDefinition<LoggerEvents> filter = Builders<LoggerEvents>.Filter.Eq("_id", new ObjectId(id));
                _loggerEvents.DeleteOne(filter);
#endif

                ret = true;
            }
            catch { }


            return ret;
        }

        /// <summary>
        /// Update expiration date for a log
        /// </summary>
        /// <param name="id"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public bool UpdateExpirationDate(string id, Nullable<DateTime> expirationdate)
        {
            bool ret = false;

            if (_loggerEvents == null)
                return ret;

            if (id.Trim().CompareTo("") == 0)
                return ret;

            try
            {
#if NETFRAMEWORK
                _loggerEvents.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", new ObjectId(id)),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggerevents_expirationdate", expirationdate)
                });
#else
                FilterDefinition<LoggerEvents> filter = Builders<LoggerEvents>.Filter.Eq("_id", new ObjectId(id));
                UpdateDefinition<LoggerEvents> update = Builders<LoggerEvents>.Update.Set("loggerevents_expirationdate", expirationdate);
                _loggerEvents.FindOneAndUpdate(
                    filter,
                    update,
                    new FindOneAndUpdateOptions<LoggerEvents>
                    {
                        ReturnDocument = ReturnDocument.After
                    });
#endif
                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Purge logged records with expiration date passed
        /// </summary>
        public bool Purge()
        {
            bool ret = false;

            try
            {
#if NETFRAMEWORK
                _loggerEvents.Remove(Query.And(
                    Query.LT("loggerevents_expirationdate", DateTime.UtcNow)
                    ));
#else
                FilterDefinition<LoggerEvents> filter = Builders<LoggerEvents>.Filter.Lt("loggerevents_expirationdate", DateTime.UtcNow);
                _loggerEvents.DeleteMany(filter);
#endif

                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Purge logged records older than days
        /// Note: use -7 to purge all log older than 7 days
        /// </summary>
        public bool PurgeFull(int days)
        {
            bool ret = false;

            if (days > 0)
                return ret;

            try
            {
#if NETFRAMEWORK
                _loggerEvents.Remove(Query.And(
                    Query.LT("loggerevents_datetime", DateTime.UtcNow.AddDays(days))
                    ));
#else
                FilterDefinition<LoggerEvents> filter = Builders<LoggerEvents>.Filter.Lt("loggerevents_datetime", DateTime.UtcNow.AddDays(days));
                _loggerEvents.DeleteMany(filter);
#endif

                ret = true;
            }
            catch { }

            return ret;
        }
    }
}
