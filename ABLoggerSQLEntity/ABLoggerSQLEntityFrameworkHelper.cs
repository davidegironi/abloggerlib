#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
#if NETFRAMEWORK
using System.Data.Entity;
using System.Data.Entity.Core.Objects;
using System.Data.Entity.Infrastructure;
using System.Reflection;
#else
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
#endif
#if NETFRAMEWORK
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System.Linq;
using System.Text.RegularExpressions;

namespace AB.Logger
{
    public static class ABLoggerSQLEntityFrameworkHelper
    {
        /// <summary>
        /// SaveChanges and log entities
        /// </summary>
        /// <param name="loggerSQLEntity"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        public static int SaveChangesAndLog(ABLoggerSQLEntity loggerSQLEntity, DbContext context)
        {
            int ret = 0;

            //get entites to log
            List<ABLoggerSQLEntity.EntitiesToLogCollection> entitesToLog = loggerSQLEntity.GetEntitiesToLog(context).ToList();

            //call base SaveChanges
            try
            {
                ret = context.SaveChanges();
            }
            catch
            {
                throw;
            }

            //log entites
            loggerSQLEntity.LogEntities(context, entitesToLog.ToArray());

            return ret;
        }

        /// <summary>
        /// SaveChanges and log entities, using a custom SaveChanges function
        /// </summary>
        /// <param name="loggerSQLEntity"></param>
        /// <param name="context"></param>
        /// <param name="SaveChanges"></param>
        /// <returns></returns>
        public static int SaveChangesAndLog(ABLoggerSQLEntity loggerSQLEntity, DbContext context, Func<int> SaveChanges)
        {
            int ret = 0;

            //get entites to log
            List<ABLoggerSQLEntity.EntitiesToLogCollection> entitesToLog = loggerSQLEntity.GetEntitiesToLog(context).ToList();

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
            loggerSQLEntity.LogEntities(context, entitesToLog.ToArray());

            return ret;
        }

        /// <summary>
        /// Get the context database name
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static string GetDatabase(DbContext context)
        {
#if NETFRAMEWORK
            string connectString = context.Database.Connection.ConnectionString.ToString();
#else
            string connectString = context.Database.GetConnectionString();
#endif
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connectString);
            return builder.InitialCatalog;
        }

        /// <summary>
        /// Get primary keys of an entity entry
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entityEntry"></param>
        /// <returns></returns>
#if NETFRAMEWORK
        public static IDictionary<string, object> GetEntityEntryKeyPairs(DbContext context, DbEntityEntry entityEntry)
#else
        public static IDictionary<string, object> GetEntityEntryKeyPairs(DbContext context, EntityEntry entityEntry)
#endif
        {
            Dictionary<string, object> selectedKeyPair = new Dictionary<string, object>();

            try
            {
#if NETFRAMEWORK
                selectedKeyPair = DbContextToObjectContext(context).ObjectStateManager.GetObjectStateEntry(entityEntry.Entity).EntityKey.EntityKeyValues.ToDictionary(kv => kv.Key, kv => kv.Value);
#else
                IEntityType entityType = context.Model.FindEntityType(entityEntry.Entity.GetType());
                IKey keys = entityType.FindPrimaryKey();
                foreach (IProperty property in keys.Properties)
                {
                    string propertyName = property.Name;
                    object propertyValue = entityEntry.Property(propertyName).CurrentValue;
                    selectedKeyPair.Add(propertyName, propertyValue);
                }
#endif
            }
            catch { }

            return selectedKeyPair;
        }

        /// <summary>
        /// Get primary keys of an entity entry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static IDictionary<string, object> GetEntityEntryKeyPairs<T>(DbContext context, T entity)
            where T : class
        {
#if NETFRAMEWORK
            DbEntityEntry entityEntry = ABLoggerSQLEntityFrameworkHelper.EntityToDbEntityEntry<T>(context, entity);
#else
            EntityEntry entityEntry = ABLoggerSQLEntityFrameworkHelper.EntityToDbEntityEntry<T>(context, entity);
#endif

            return GetEntityEntryKeyPairs(context, entityEntry);
        }

        /// <summary>
        /// Get the database table mapped by an entity entry
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entityEntry"></param>
        /// <returns></returns>
#if NETFRAMEWORK
        public static string GetEntityEntryTableName(DbContext context, DbEntityEntry entityEntry)
#else
        public static string GetEntityEntryTableName(DbContext context, EntityEntry entityEntry)
#endif
        {
            string table = null;

            try
            {
#if NETFRAMEWORK
                Type t = ObjectContext.GetObjectType(entityEntry.Entity.GetType());
                MethodInfo method = typeof(ABLoggerSQLEntityFrameworkHelper).GetMethod("GetTableName");
                MethodInfo genericMethod = method.MakeGenericMethod(t);
                table = genericMethod.Invoke(null, new object[] { ((IObjectContextAdapter)context).ObjectContext }).ToString();
#else
                IEntityType entityType = context.Model.FindEntityType(entityEntry.Entity.GetType());
                table = entityType.GetTableName();
#endif

                //exclude bracket
                try
                {
                    MatchCollection matches = new Regex("\\[(?<table>.*?)\\]").Matches(table);
                    Match match = matches[matches.Count - 1];
                    table = match.Groups["table"].Value;
                }
                catch { }
            }
            catch { }

            return table;
        }

        /// <summary>
        /// Get the database table mapped by an entity entry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static string GetEntityEntryTableName<T>(DbContext context, T entity)
            where T : class
        {
#if NETFRAMEWORK
            DbEntityEntry entityEntry = ABLoggerSQLEntityFrameworkHelper.EntityToDbEntityEntry<T>(context, entity);
#else
            EntityEntry entityEntry = ABLoggerSQLEntityFrameworkHelper.EntityToDbEntityEntry<T>(context, entity);
#endif

            return GetEntityEntryTableName(context, entityEntry);
        }

        /// <summary>
        /// Transform a typed entity to DbEntityEntry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
#if NETFRAMEWORK
        public static DbEntityEntry EntityToDbEntityEntry<T>(this DbContext context, T entity)
#else
        public static EntityEntry EntityToDbEntityEntry<T>(this DbContext context, T entity)
#endif
            where T : class
        {
            return context.Entry<T>(entity);
        }

#if NETFRAMEWORK
        /// <summary>
        /// Convert a DbContext to ObjectContext
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public static ObjectContext DbContextToObjectContext(DbContext context)
        {
            return ((IObjectContextAdapter)context).ObjectContext;
        }
#endif

        /// <summary>
        /// Get the database table name mapped by an entity entry
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="context"></param>
        /// <returns></returns>
#if NETFRAMEWORK
        public static string GetTableName<T>(this ObjectContext context)
#else
        public static string GetTableName<T>(this DbContext context)
#endif
            where T : class
        {
            string table = null;

            try
            {
#if NETFRAMEWORK
                string sql = context.CreateObjectSet<T>().ToTraceString();
                Regex regex = new Regex("FROM (?<table>.*) AS");
                Match match = regex.Match(sql);
                table = match.Groups["table"].Value;
#else
                IEntityType entityType = context.Model.FindEntityType(typeof(T));
                table = entityType.GetTableName();
#endif
            }
            catch { }

            return table;
        }
    }
}
