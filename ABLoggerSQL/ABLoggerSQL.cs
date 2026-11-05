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
    public class ABLoggerSQL
    {
        /// <summary>
        /// Logger actions
        /// </summary>
        public enum Action { SELECT, INSERT, UPDATE, DELETE, OTHER };

        /// <summary>
        /// Default Mongo collection name
        /// </summary>
        public const string LoggerSQLCollectionName = "log_loggersql";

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
        private MongoCollection<LoggerSQL> _loggerSQL = null;
#else
        private IMongoCollection<LoggerSQL> _loggerSQL = null;
#endif

        /// <summary>
        /// Get or Set Application name to log
        /// </summary>
        public string Application { get; set; }

        /// <summary>
        /// Get or Set application Module name to log
        /// </summary>
        public string Module { get; set; }

        /// <summary>
        /// Get or Set Username to log
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Get or Set Database name to log
        /// </summary>
        public string Database { get; set; }

        /// <summary>
        /// Get or Set expiration days for log
        /// </summary>
        public Nullable<int> ExpirationDays { get; set; }

        /// <summary>
        /// Default expiration days
        /// </summary>
        public const int DefaultExpirationDays = 180;

        /// <summary>
        /// Set default properties values
        /// </summary>
        private void SetDefaultProperties()
        {
            Application = null;
            Module = null;
            Username = null;
            Database = null;
            ExpirationDays = DefaultExpirationDays;
        }

        /// <summary>
        /// Initialize the SQL Logger
        /// </summary>
        /// <param name="mongoConnectionString"></param>
#pragma warning disable
        public ABLoggerSQL(string mongoConnectionString)
        {
            try
            {
#if NETFRAMEWORK
                MongoServer server = (new MongoClient(mongoConnectionString)).GetServer();
                _database = server.GetDatabase(MongoUrl.Create(mongoConnectionString).DatabaseName);
                _loggerSQL = _database.GetCollection<LoggerSQL>(LoggerSQLCollectionName);
                //create indexes
                if (!_loggerSQL.IndexExists("loggersql_datetime"))
                    _loggerSQL.CreateIndex("loggersql_datetime");
                if (!_loggerSQL.IndexExists("loggersql_expirationdate"))
                    _loggerSQL.CreateIndex("loggersql_expirationdate");
                if (!_loggerSQL.IndexExists("loggersql_whereid"))
                    _loggerSQL.CreateIndex("loggersql_whereid");
                if (!_loggerSQL.IndexExists("loggersql_database"))
                    _loggerSQL.CreateIndex("loggersql_database");
                if (!_loggerSQL.IndexExists("loggersql_table"))
                    _loggerSQL.CreateIndex("loggersql_table");
#else
                MongoClient client = new MongoClient(mongoConnectionString);
                _database = client.GetDatabase(MongoUrl.Create(mongoConnectionString).DatabaseName);
                _loggerSQL = _database.GetCollection<LoggerSQL>(LoggerSQLCollectionName);
                //create indexes
                if (!_loggerSQL.Indexes.List().ToList().Any(index => index["key"].AsBsonDocument.Elements.Any(element => element.Name == "loggersql_datetime")))
                    _loggerSQL.Indexes.CreateOne(new CreateIndexModel<LoggerSQL>(Builders<LoggerSQL>.IndexKeys.Ascending("loggersql_datetime"), new CreateIndexOptions { Unique = false }));
                if (!_loggerSQL.Indexes.List().ToList().Any(index => index["key"].AsBsonDocument.Elements.Any(element => element.Name == "loggersql_expirationdate")))
                    _loggerSQL.Indexes.CreateOne(new CreateIndexModel<LoggerSQL>(Builders<LoggerSQL>.IndexKeys.Ascending("loggersql_expirationdate"), new CreateIndexOptions { Unique = false }));
                if (!_loggerSQL.Indexes.List().ToList().Any(index => index["key"].AsBsonDocument.Elements.Any(element => element.Name == "loggersql_whereid")))
                    _loggerSQL.Indexes.CreateOne(new CreateIndexModel<LoggerSQL>(Builders<LoggerSQL>.IndexKeys.Ascending("loggersql_whereid"), new CreateIndexOptions { Unique = false }));
                if (!_loggerSQL.Indexes.List().ToList().Any(index => index["key"].AsBsonDocument.Elements.Any(element => element.Name == "loggersql_database")))
                    _loggerSQL.Indexes.CreateOne(new CreateIndexModel<LoggerSQL>(Builders<LoggerSQL>.IndexKeys.Ascending("loggersql_database"), new CreateIndexOptions { Unique = false }));
                if (!_loggerSQL.Indexes.List().ToList().Any(index => index["key"].AsBsonDocument.Elements.Any(element => element.Name == "loggersql_table")))
                    _loggerSQL.Indexes.CreateOne(new CreateIndexModel<LoggerSQL>(Builders<LoggerSQL>.IndexKeys.Ascending("loggersql_table"), new CreateIndexOptions { Unique = false }));
#endif
            }
            catch { }

            SetDefaultProperties();
        }

        /// <summary>
        /// Initialize the SQL Logger, set the default Username
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        public ABLoggerSQL(string mongoConnectionString, string username)
            : this(mongoConnectionString)
        {
            Username = username;
        }

        /// <summary>
        /// Initialize the SQL Logger, set the default Username and Application
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        public ABLoggerSQL(string mongoConnectionString, string username, string application)
            : this(mongoConnectionString, username)
        {
            Application = application;
        }

        /// <summary>
        /// Initialize the SQL Logger, set the default Username, Application and Module
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        public ABLoggerSQL(string mongoConnectionString, string username, string application, string module)
            : this(mongoConnectionString, username, application)
        {
            Module = module;
        }

        /// <summary>
        /// Initialize the SQL Logger, set the default Username, Application, Module and Database
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="database"></param>
        public ABLoggerSQL(string mongoConnectionString, string username, string application, string module, string database)
            : this(mongoConnectionString, username, application, module)
        {
            Database = database;
        }

        /// <summary>
        /// Initialize the SQL Logger, set the default Username, Database, Application, Module, Datbase and ExpirationDays
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="database"></param>
        /// <param name="expirationdays"></param>
        public ABLoggerSQL(string mongoConnectionString, string username, string application, string module, string database, Nullable<int> expirationdays)
            : this(mongoConnectionString, username, application, module, database)
        {
            ExpirationDays = expirationdays;
        }

        /// <summary>
        /// Log a database table change
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="username"></param>
        /// <param name="database"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string username, string database, string application, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            string ret = null;

            if (_loggerSQL == null)
                return ret;

            if (username != null && username.Trim().CompareTo("") == 0 ||
                database != null && database.Trim().CompareTo("") == 0 ||
                application != null && application.Trim().CompareTo("") == 0 ||
                module != null && module.Trim().CompareTo("") == 0)
                return ret;

            if (whereid != null && whereid.Trim().CompareTo("") != 0 &&
                (database != null && database.Trim().CompareTo("") == 0 ||
                 table != null && table.Trim().CompareTo("") == 0))
                return ret;

            try
            {
                LoggerSQL log = new LoggerSQL();
                log.loggersql_application = application;
                log.loggersql_module = module;
                log.loggersql_sqlaction = sqlaction.ToString();
                log.loggersql_database = database;
                log.loggersql_table = table;
                log.loggersql_whereid = whereid;
                log.loggersql_freezequery = freezequery;
                log.loggersql_query = query;
                log.loggersql_freezeentity = freezeentity;
                log.loggersql_text = text;
                log.loggersql_username = username;
                log.loggersql_datetime = DateTime.UtcNow;
                log.loggersql_expirationdate = expirationdate;
#if NETFRAMEWORK
                _loggerSQL.Save(log);
#else
                IMongoCollection<LoggerSQL> typedCollection = _database.GetCollection<LoggerSQL>(LoggerSQLCollectionName);
                typedCollection.InsertOne(log);
#endif

                ret = log._id.ToString();
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Log a database table change, use default Username
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="database"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string database, string application, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            return Log(sqlaction, Username, database, application, module, table, whereid, freezequery, query, freezeentity, text, expirationdate);
        }

        /// <summary>
        /// Log a database table change, use default Usernamee and ExpirationDays
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="database"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string database, string application, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text)
        {
            return Log(sqlaction, Username, database, application, module, table, whereid, freezequery, query, freezeentity, text, (ExpirationDays == null ? (Nullable<DateTime>)null : DateTime.Now.AddDays((int)ExpirationDays)));
        }

        /// <summary>
        /// Log a database table change, use default Username and Database
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string application, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            return Log(sqlaction, Username, Database, application, module, table, whereid, freezequery, query, freezeentity, text, expirationdate);
        }

        /// <summary>
        /// Log a database table change, use default Username and Database and ExpirationDays
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string application, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text)
        {
            return Log(sqlaction, Username, Database, application, module, table, whereid, freezequery, query, freezeentity, text, (ExpirationDays == null ? (Nullable<DateTime>)null : DateTime.Now.AddDays((int)ExpirationDays)));
        }

        /// <summary>
        /// Log a database table change, use default Username, Database and Application
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            return Log(sqlaction, Username, Database, Application, module, table, whereid, freezequery, query, freezeentity, text, expirationdate);
        }

        /// <summary>
        /// Log a database table change, use default Username, Database and Application and ExpirationDays
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text)
        {
            return Log(sqlaction, Username, Database, Application, module, table, whereid, freezequery, query, freezeentity, text, (ExpirationDays == null ? (Nullable<DateTime>)null : DateTime.Now.AddDays((int)ExpirationDays)));
        }

        /// <summary>
        /// Log a database table change, use default Username, Database, Application and Module
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            return Log(sqlaction, Username, Database, Application, Module, table, whereid, freezequery, query, freezeentity, text, expirationdate);
        }

        /// <summary>
        /// Log a database table change, use default Username, Database, Application, Module and ExpirationDays
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string table, string whereid, string freezequery, string query, string freezeentity, string text)
        {
            return Log(sqlaction, Username, Database, Application, Module, table, whereid, freezequery, query, freezeentity, text, (ExpirationDays == null ? (Nullable<DateTime>)null : DateTime.Now.AddDays((int)ExpirationDays)));
        }

        /// <summary>
        /// Get logged SQL that matches selected criteria
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public IEnumerable<LoggerSQL> GetLogs(Expression<Func<LoggerSQL, bool>> criteria)
        {
            IEnumerable<LoggerSQL> ret = Enumerable.Empty<LoggerSQL>();

            if (_loggerSQL == null)
                return ret;

            try
            {
#if NETFRAMEWORK
                MongoCursor<LoggerSQL> loggersqlt = _loggerSQL.Find(Query<LoggerSQL>.Where(criteria)).SetSortOrder(SortBy.Ascending("loggersql_datetime"));
                ret = loggersqlt.ToList<LoggerSQL>();
#else
                IMongoCollection<LoggerSQL> collection = _loggerSQL as IMongoCollection<LoggerSQL>;
                ret = collection.Find(criteria)
                                .SortBy(r => r.loggersql_datetime)
                                .ToList();
#endif

                ret.ToList().ForEach(r => r._idstring = r._id.ToString());
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Get logged SQL that matches selected criteria
        /// </summary>
        /// <param name="database"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <returns></returns>
        public IEnumerable<LoggerSQL> GetLogs(string database, string table, string whereid)
        {
            IEnumerable<LoggerSQL> ret = Enumerable.Empty<LoggerSQL>();

            if (_loggerSQL == null)
                return ret;

            if (database.Trim().CompareTo("") == 0 ||
                table.Trim().CompareTo("") == 0 ||
                whereid.Trim().CompareTo("") == 0)
                return ret;

#if NETFRAMEWORK
            try
            {
                MongoCursor<LoggerSQL> logs = _loggerSQL.Find(Query.And(
                    Query.EQ("loggersql_database", database.Trim()),
                    Query.EQ("loggersql_table", table.Trim()),
                    Query.EQ("loggersql_whereid", whereid.Trim())))
                    .SetSortOrder(SortBy.Ascending("loggersql_datetime"));
                ret = logs.ToList();
                ret.ToList().ForEach(r => r._idstring = r._id.ToString());
            }
            catch { }
#else
            ret = GetLogs(r =>
                r.loggersql_database == database.Trim() &&
                r.loggersql_table == table.Trim() &&
                r.loggersql_whereid == whereid.Trim());
#endif

            return ret;
        }

        /// <summary>
        /// Get logged SQL that matches selected criteria, using default Database
        /// </summary>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <returns></returns>
        public IEnumerable<LoggerSQL> GetLogs(string table, string whereid)
        {
            return GetLogs(Database, table, whereid);
        }

        /// <summary>
        /// Remove the selected log
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(string id)
        {
            bool ret = false;

            if (_loggerSQL == null)
                return false;

            if (id.Trim().CompareTo("") == 0)
                return false;

            try
            {
#if NETFRAMEWORK
                _loggerSQL.Remove(Query.EQ("_id", new ObjectId(id)));

#else
                FilterDefinition<LoggerSQL> filter = Builders<LoggerSQL>.Filter.Eq("_id", new ObjectId(id));
                _loggerSQL.DeleteOne(filter);
#endif

                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Update sql action
        /// </summary>
        /// <param name="id"></param>
        /// <param name="sqlaction"></param>
        /// <returns></returns>
        public bool UpdateSqlAction(string id, ABLoggerSQL.Action sqlaction)
        {
            bool ret = false;

            if (_loggerSQL == null)
                return false;

            if (id.Trim().CompareTo("") == 0)
                return false;

            try
            {
#if NETFRAMEWORK
                _loggerSQL.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", new ObjectId(id)),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggersql_sqlaction", sqlaction.ToString())
                });
#else
                FilterDefinition<LoggerSQL> filter = Builders<LoggerSQL>.Filter.Eq("_id", new ObjectId(id));
                UpdateDefinition<LoggerSQL> update = Builders<LoggerSQL>.Update.Set("loggersql_sqlaction", sqlaction.ToString());
                _loggerSQL.FindOneAndUpdate(
                    filter,
                    update,
                    new FindOneAndUpdateOptions<LoggerSQL>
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
        /// Update expiration date
        /// </summary>
        /// <param name="id"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public bool UpdateExpirationDate(string id, Nullable<DateTime> expirationdate)
        {
            bool ret = false;

            if (_loggerSQL == null)
                return false;

            if (id.Trim().CompareTo("") == 0)
                return false;

            try
            {
#if NETFRAMEWORK
                _loggerSQL.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", new ObjectId(id)),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggersql_expirationdate", expirationdate)
                });
#else
                FilterDefinition<LoggerSQL> filter = Builders<LoggerSQL>.Filter.Eq("_id", new ObjectId(id));
                UpdateDefinition<LoggerSQL> update = Builders<LoggerSQL>.Update.Set("loggersql_expirationdate", expirationdate);
                _loggerSQL.FindOneAndUpdate(
                    filter,
                    update,
                    new FindOneAndUpdateOptions<LoggerSQL>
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
        /// Update text
        /// </summary>
        /// <param name="id"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public bool UpdateText(string id, string text)
        {
            bool ret = false;

            if (_loggerSQL == null)
                return false;

            if (id.Trim().CompareTo("") == 0)
                return false;

            try
            {
#if NETFRAMEWORK
                _loggerSQL.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", new ObjectId(id)),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggersql_text", text)
                });
#else
                FilterDefinition<LoggerSQL> filter = Builders<LoggerSQL>.Filter.Eq("_id", new ObjectId(id));
                UpdateDefinition<LoggerSQL> update = Builders<LoggerSQL>.Update.Set("loggersql_text", text);
                _loggerSQL.FindOneAndUpdate(
                    filter,
                    update,
                    new FindOneAndUpdateOptions<LoggerSQL>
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
                _loggerSQL.Remove(Query.And(
                    Query.LT("loggersql_expirationdate", DateTime.UtcNow)
                    ));
#else
                FilterDefinition<LoggerSQL> filter = Builders<LoggerSQL>.Filter.Lt("loggersql_expirationdate", DateTime.UtcNow);
                _loggerSQL.DeleteMany(filter);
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
                _loggerSQL.Remove(Query.And(
                    Query.LT("loggersql_datetime", DateTime.UtcNow.AddDays(days))
                    ));
#else
                FilterDefinition<LoggerSQL> filter = Builders<LoggerSQL>.Filter.Lt("loggersql_datetime", DateTime.UtcNow.AddDays(days));
                _loggerSQL.DeleteMany(filter);
#endif

                ret = true;
            }
            catch { }

            return ret;
        }
    }

}
