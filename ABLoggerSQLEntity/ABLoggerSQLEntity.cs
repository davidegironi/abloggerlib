#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using MongoDB.Bson.IO;
using MongoDB.Bson.Serialization;
using System;
using System.Collections.Generic;
#if NETFRAMEWORK
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Reflection;
#else
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
#endif
using System.IO;
using System.Linq;

namespace AB.Logger
{
    public class ABLoggerSQLEntity : ABLoggerSQL
    {
        /// <summary>
        /// Logger entity states
        /// </summary>
        public enum EntityStates { ALL, ADDED, DELETED, MODIFIED };

        /// <summary>
        /// Store entities status before save changes here
        /// </summary>
        public class EntitiesToLogCollection
        {
#if NETFRAMEWORK
            public DbEntityEntry entityEntry { get; set; }
#else
            public EntityEntry entityEntry { get; set; }
#endif
            public Action loggerSQLAction { get; set; }
            public IDictionary<string, object> entityEntryKey { get; set; }
            public string databaseTable { get; set; }
        }

        /// <summary>
        /// Get or Set LoggerSQLEntityState name to log
        /// </summary>
        public EntityStates LoggerSQLEntityState { get; set; }

        /// <summary>
        /// Get or Set LogOnlyLastOne entity changed
        /// </summary>
        public bool LogOnlyLastOne { get; set; }

        /// <summary>
        /// Get or Set Text value to Log
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// Set default properties values
        /// </summary>
        private void SetDefaultProperties()
        {
            Text = null;
            LoggerSQLEntityState = EntityStates.ALL;
            LogOnlyLastOne = false;
        }

        /// <summary>
        /// Initialize the Entity Logger
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        public ABLoggerSQLEntity(string mongoConnectionString)
            : base(mongoConnectionString)
        {
            SetDefaultProperties();
        }

        /// <summary>
        /// Initialize the Entity Logger, set the default Username
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        public ABLoggerSQLEntity(string mongoConnectionString, string username)
            : base(mongoConnectionString, username)
        {
            SetDefaultProperties();
        }

        /// <summary>
        /// Initialize the Entity Logger, set the default Username and Application
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        public ABLoggerSQLEntity(string mongoConnectionString, string username, string application)
            : base(mongoConnectionString, username, application)
        {
            SetDefaultProperties();
        }

        /// <summary>
        /// Initialize the Entity Logger, set the default Username, Application and Module
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        public ABLoggerSQLEntity(string mongoConnectionString, string username, string application, string module)
            : base(mongoConnectionString, username, application, module)
        {
            SetDefaultProperties();
        }

        /// <summary>
        /// Initialize the Entity Logger, set the default Username, Application, Module and Database
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="database"></param>
        public ABLoggerSQLEntity(string mongoConnectionString, string username, string application, string module, string database)
            : base(mongoConnectionString, username, application, module, database)
        {
            SetDefaultProperties();
        }

        /// <summary>
        /// Initialize the Entity Logger, set the default Username, Application, Module, Database and ExpirationDays
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="database"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="expirationdays"></param>
        public ABLoggerSQLEntity(string mongoConnectionString, string username, string application, string module, string database, Nullable<int> expirationdays)
            : base(mongoConnectionString, username, application, module, database, expirationdays)
        {
            SetDefaultProperties();
        }

        /// <summary>
        /// Serialize a whereId dictionary to string
        /// </summary>
        /// <param name="whereid"></param>
        /// <returns></returns>
        public static string SerializeWhereId(IDictionary<string, object> whereid)
        {
            string ret = "";

            //sort by key
            whereid = whereid.OrderBy(key => key.Key).ToDictionary((keyItem) => keyItem.Key, (valueItem) => valueItem.Value);

            //serialize to string
            try
            {
                using (StringWriter stringWriter = new StringWriter())
                {
                    using (JsonWriter jsonWriter = new JsonWriter(stringWriter, JsonWriterSettings.Defaults))
                    {
                        BsonSerializer.Serialize(jsonWriter, typeof(Dictionary<string, object>), whereid);
                    }
                    ret = stringWriter.ToString();
                }
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Deserialize a whereId string to dictionary
        /// </summary>
        /// <param name="whereId"></param>
        /// <returns></returns>
        public static IDictionary<string, object> DeserializeWhereId(string whereId)
        {
            Dictionary<string, object> ret = new Dictionary<string, object>();

            //deserialize to dictionary
            try
            {
                ret = BsonSerializer.Deserialize(whereId, typeof(Dictionary<string, object>)) as Dictionary<string, object>;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Serialize a FreezeEntity
        /// </summary>
        /// <param name="entityEntry"></param>
        /// <returns></returns>
        public static string SerializeFreezeEntity(Dictionary<string, object> freezeEntity)
        {
            string ret = null;

            try
            {
                //serialize the object, ignore any loop if exists
                using (StringWriter stringWriter = new StringWriter())
                {
                    using (JsonWriter jsonWriter = new JsonWriter(stringWriter, JsonWriterSettings.Defaults))
                    {
                        BsonSerializer.Serialize(jsonWriter, typeof(Dictionary<string, object>), freezeEntity);
                    }
                    ret = stringWriter.ToString();
                }
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Deserialize a json representation of a FreezeEntity to a Dictionary
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public static IDictionary<string, object> DeserializeFreezeEntityToDictionary(string json)
        {
            IDictionary<string, object> ret = null;

            try
            {
                ret = BsonSerializer.Deserialize(json, typeof(Dictionary<string, object>)) as Dictionary<string, object>;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Serialize a DbEntityEntry
        /// </summary>
        /// <param name="entityEntry"></param>
        /// <returns></returns>
#if NETFRAMEWORK
        public static string SerializeEntity(DbEntityEntry entityEntry)
#else
        public static string SerializeEntity(EntityEntry entityEntry)
#endif
        {
            string ret = null;

            try
            {
                Dictionary<string, object> o = new Dictionary<string, object>();
                //get scalar properties of the entity
#if NETFRAMEWORK
                List<string> scalarProperties = entityEntry.CurrentValues.PropertyNames.ToList();
#else
                List<string> scalarProperties = entityEntry.CurrentValues.Properties.Select(p => p.Name).ToList();
#endif
                //build the object
                foreach (PropertyInfo pt in entityEntry.Entity.GetType().GetProperties())
                {
                    if (scalarProperties.Contains(pt.Name)) //just consider scalar properies
                    {
                        string propertyName = pt.Name;
                        var propertyValue = pt.GetValue(entityEntry.Entity, null);
                        o.Add(propertyName, propertyValue);
                    }
                }

                ret = SerializeFreezeEntity(o);
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Deserialize a json representation of a DbEntityEntry to a Dictionary
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public static IDictionary<string, object> DeserializeEntityToDictionary(string json)
        {
            return DeserializeFreezeEntityToDictionary(json);
        }

        /// <summary>
        /// Get entities to be logged for the context passed, with selected EntityState
        /// </summary>
        /// <param name="context"></param>
        /// <param name="loggerSQLEntityState"></param>
        /// <param name="logOnlyLastOne"></param>
        /// <returns></returns>
        public IList<EntitiesToLogCollection> GetEntitiesToLog(DbContext context, EntityStates loggerSQLEntityState, bool logOnlyLastOne)
        {
            List<EntitiesToLogCollection> entitiesToLog = new List<EntitiesToLogCollection>();

            //get entities to log
#if NETFRAMEWORK
            List<DbEntityEntry> entityEntries = GetEntityEntriesToLog(context, loggerSQLEntityState, null).ToList();
            if (logOnlyLastOne)
                entityEntries = entityEntries.Reverse<DbEntityEntry>().ToList();
#else
            List<EntityEntry> entityEntries = GetEntityEntriesToLog(context, loggerSQLEntityState, null).ToList();
            if (logOnlyLastOne)
                entityEntries = entityEntries.Reverse<EntityEntry>().ToList();
#endif

#if NETFRAMEWORK
            foreach (DbEntityEntry entityEntry in entityEntries)
#else
            foreach (EntityEntry entityEntry in entityEntries)
#endif
            {
                EntitiesToLogCollection entityToLog = new EntitiesToLogCollection();
                entityToLog.entityEntry = entityEntry;
                entityToLog.databaseTable = ABLoggerSQLEntityFrameworkHelper.GetEntityEntryTableName(context, entityEntry);
                entityToLog.loggerSQLAction = ConvertEntityStateToLoggerSQLAction(context, entityEntry);
                entityToLog.entityEntryKey = ABLoggerSQLEntityFrameworkHelper.GetEntityEntryKeyPairs(context, entityEntry);
                entitiesToLog.Add(entityToLog);

                if (logOnlyLastOne)
                    break;
            }

            return entitiesToLog;
        }

        /// <summary>
        /// Get entities to be logged for the context passed, use default EntityState
        /// </summary>
        /// <param name="context"></param>
        /// <param name="logOnlyLastOne"></param>
        /// <returns></returns>
        public IList<EntitiesToLogCollection> GetEntitiesToLog(DbContext context, bool logOnlyLastOne)
        {
            return GetEntitiesToLog(context, LoggerSQLEntityState, logOnlyLastOne);
        }

        /// <summary>
        /// Get entities to be logged for the context passed, use default LogOnlyLastOne
        /// </summary>
        /// <param name="context"></param>
        /// <param name="loggerSQLEntityState"></param>
        /// <returns></returns>
        public IList<EntitiesToLogCollection> GetEntitiesToLog(DbContext context, EntityStates loggerSQLEntityState)
        {
            return GetEntitiesToLog(context, loggerSQLEntityState, LogOnlyLastOne);
        }

        /// <summary>
        /// Get entities to be logged for the context passed, use default EntityState and LogOnlyLastOne
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public IList<EntitiesToLogCollection> GetEntitiesToLog(DbContext context)
        {
            return GetEntitiesToLog(context, LoggerSQLEntityState, LogOnlyLastOne);
        }

        /// <summary>
        /// Log all the entities for the context passed
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entitiesToLog"></param>
        /// <param name="username"></param>
        /// <param name="database"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        public void LogEntities(DbContext context, EntitiesToLogCollection[] entitiesToLog, string username, string database, string application, string module, string text, Nullable<DateTime> expirationdate)
        {
            //log entities
            foreach (EntitiesToLogCollection entityToLog in entitiesToLog)
            {
#if NETFRAMEWORK
                DbEntityEntry entityEntry = entityToLog.entityEntry;
#else
                EntityEntry entityEntry = entityToLog.entityEntry;
#endif
                Action loggerSQLAction = entityToLog.loggerSQLAction;
                string databaseTable = entityToLog.databaseTable;

                string freezeentity = SerializeEntity(entityEntry);

                string whereid = SerializeWhereId(entityToLog.entityEntryKey);
                if (loggerSQLAction == Action.INSERT)
                    whereid = SerializeWhereId(ABLoggerSQLEntityFrameworkHelper.GetEntityEntryKeyPairs(context, entityEntry));

                Log(loggerSQLAction, username, database, application, module, databaseTable, whereid, null, null, freezeentity, text, expirationdate);
            }
        }

        /// <summary>
        /// Log all the entities for the context passed, using default Username
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entitiesToLog"></param>
        /// <param name="database"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        public void LogEntities(DbContext context, EntitiesToLogCollection[] entitiesToLog, string database, string application, string module, string text, Nullable<DateTime> expirationdate)
        {
            LogEntities(context, entitiesToLog, Username, database, application, module, text, expirationdate);
        }

        /// <summary>
        /// Log all the entities for the context passed, using default Username and Database
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entitiesToLog"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        public void LogEntities(DbContext context, EntitiesToLogCollection[] entitiesToLog, string application, string module, string text, Nullable<DateTime> expirationdate)
        {
            LogEntities(context, entitiesToLog, Username, Database, application, module, text, expirationdate);
        }

        /// <summary>
        /// Log all the entities for the context passed, using default Username, Database and Application
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entitiesToLog"></param>
        /// <param name="module"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        public void LogEntities(DbContext context, EntitiesToLogCollection[] entitiesToLog, string module, string text, Nullable<DateTime> expirationdate)
        {
            LogEntities(context, entitiesToLog, Username, Database, Application, module, text, expirationdate);
        }

        /// <summary>
        /// Log all the entities for the context passed, using default Username, Database, Application and Module
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entitiesToLog"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        public void LogEntities(DbContext context, EntitiesToLogCollection[] entitiesToLog, string text, Nullable<DateTime> expirationdate)
        {
            LogEntities(context, entitiesToLog, Username, Database, Application, Module, text, expirationdate);
        }

        /// <summary>
        /// Log all the entities for the context passed, using default Username, Database, Application, Module and Text
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entitiesToLog"></param>
        /// <param name="expirationdate"></param>
        public void LogEntities(DbContext context, EntitiesToLogCollection[] entitiesToLog, Nullable<DateTime> expirationdate)
        {
            LogEntities(context, entitiesToLog, Username, Database, Application, Module, Text, expirationdate);
        }

        /// <summary>
        /// Log all the entities for the context passed, using default Username, Database, Application and Module, Text and ExpirationDays
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entitiesToLog"></param>
        public void LogEntities(DbContext context, EntitiesToLogCollection[] entitiesToLog)
        {
            LogEntities(context, entitiesToLog, Username, Database, Application, Module, Text, (ExpirationDays == null ? (Nullable<DateTime>)null : DateTime.Now.AddDays((int)ExpirationDays)));
        }

        /// <summary>
        /// SaveChanges using the passed function and Log data
        /// </summary>
        /// <param name="_loggerSQLEntity"></param>
        /// <param name="context"></param>
        /// <param name="SaveChanges"></param>
        /// <returns></returns>
        public static int SaveChangesAndLog(ABLoggerSQLEntity _loggerSQLEntity, DbContext context, Func<int> SaveChanges)
        {
            int ret = 0;

            //get entites to log
            List<ABLoggerSQLEntity.EntitiesToLogCollection> entitesToLog = _loggerSQLEntity.GetEntitiesToLog(context).ToList();

            //call base SaveChanges
            try
            {
                ret = SaveChanges();
            }
            catch
            {
                throw;
            }

            //log entites
            _loggerSQLEntity.LogEntities(context, entitesToLog.ToArray());

            return ret;
        }

        /// <summary>
        /// Get entity entries to Log
        /// </summary>
        /// <param name="context"></param>
        /// <param name="loggerSQLEntityState"></param>
        /// <param name="entityEntryKeyPairs"></param>
        /// <returns></returns>
#if NETFRAMEWORK
        private static IList<DbEntityEntry> GetEntityEntriesToLog(DbContext context, EntityStates loggerSQLEntityState, IDictionary<string, object> entityEntryKeyPairs)
#else
        private static IList<EntityEntry> GetEntityEntriesToLog(DbContext context, EntityStates loggerSQLEntityState, IDictionary<string, object> entityEntryKeyPairs)
#endif
        {
#if NETFRAMEWORK
            List<DbEntityEntry> entities = new List<DbEntityEntry>();
#else
            List<EntityEntry> entities = new List<EntityEntry>();
#endif

            try
            {
                //get all entities
#if NETFRAMEWORK
                List<DbEntityEntry> entityEntries = new List<DbEntityEntry>();
#else
                List<EntityEntry> entityEntries = new List<EntityEntry>();
#endif
                if (loggerSQLEntityState == EntityStates.ADDED)
                    entityEntries = context.ChangeTracker.Entries().Where(e => e.State == EntityState.Added).ToList();
                else if (loggerSQLEntityState == EntityStates.MODIFIED)
                    entityEntries = context.ChangeTracker.Entries().Where(e => e.State == EntityState.Modified).ToList();
                else if (loggerSQLEntityState == EntityStates.DELETED)
                    entityEntries = context.ChangeTracker.Entries().Where(e => e.State == EntityState.Deleted).ToList();
                else
                    entityEntries = context.ChangeTracker.Entries().Where(e =>
                        e.State == EntityState.Added ||
                        e.State == EntityState.Modified ||
                        e.State == EntityState.Deleted).ToList();

                //filter entities
                if (entityEntryKeyPairs != null && entityEntryKeyPairs.Keys.Count > 0)
                {
#if NETFRAMEWORK
                    foreach (DbEntityEntry entity in entityEntries)
#else
                    foreach (EntityEntry entity in entityEntries)
#endif
                    {
                        IDictionary<string, object> selectedKeyPair = ABLoggerSQLEntityFrameworkHelper.GetEntityEntryKeyPairs(context, entity);
                        if (DictionaryEqual<string, object>(selectedKeyPair, entityEntryKeyPairs))
                        {
                            entities.Add(entity);
                        }
                    }
                }
                else
                {
                    entities = entityEntries;
                }
            }
            catch { }

            return entities;
        }

        /// <summary>
        /// Compare two Dictionary
        /// </summary>
        /// <typeparam name="TKey"></typeparam>
        /// <typeparam name="TValue"></typeparam>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <returns></returns>
        private static bool DictionaryEqual<TKey, TValue>(IDictionary<TKey, TValue> first, IDictionary<TKey, TValue> second)
        {
            if (first == second) return true;
            if ((first == null) || (second == null)) return false;
            if (first.Count != second.Count) return false;

            var comparer = EqualityComparer<TValue>.Default;

            foreach (KeyValuePair<TKey, TValue> kvp in first)
            {
                TValue secondValue;
                if (!second.TryGetValue(kvp.Key, out secondValue)) return false;
                if (!comparer.Equals(kvp.Value, secondValue)) return false;
            }
            return true;
        }

        /// <summary>
        /// Convert an entity entry state to a LoggerSQLAction
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entityEntry"></param>
        /// <returns></returns>
#if NETFRAMEWORK
        private static Action ConvertEntityStateToLoggerSQLAction(DbContext context, DbEntityEntry entityEntry)
#else
        private static Action ConvertEntityStateToLoggerSQLAction(DbContext context, EntityEntry entityEntry)
#endif
        {
            Action ret = Action.OTHER;

            try
            {
#if NETFRAMEWORK
                switch (((IObjectContextAdapter)context).ObjectContext.ObjectStateManager.GetObjectStateEntry(entityEntry.Entity).State)
#else
                switch (entityEntry.State)
#endif
                {
                    case EntityState.Added:
                        ret = Action.INSERT;
                        break;
                    case EntityState.Deleted:
                        ret = Action.DELETE;
                        break;
                    case EntityState.Modified:
                        ret = Action.UPDATE;
                        break;
                    default:
                        break;
                }
            }
            catch { }

            return ret;
        }
    }

}
