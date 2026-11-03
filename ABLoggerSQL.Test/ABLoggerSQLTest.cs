using AB.Logger.Helpers;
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
using System.Data;
#if NETFRAMEWORK
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System.IO;
using System.Linq;

namespace AB.Logger.Test
{
    [TestFixture]
    public class ABLoggerSQLTest
    {
        private ABLoggerSQL loggersql = null;

#if NETFRAMEWORK
        private MongoCollection<LoggerSQL> _loggerSQL = null;
#else
        private IMongoCollection<LoggerSQL> _loggerSQL = null;
#endif

        private string database = "tst_abloggertest";

#pragma warning disable
        public ABLoggerSQLTest()
        {
#if !NETFRAMEWORK
            File.Copy($"{System.Reflection.Assembly.GetExecutingAssembly().Location}.config", ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None).FilePath, true);
#endif
            Directory.SetCurrentDirectory(TestContext.CurrentContext.TestDirectory);

            //build test data
            string username = "username";
            string application = "ABLoggerSQL.Test";
            string module = "MainModule";

#if NETFRAMEWORK
            MongoDatabase _database = null;
#else
            IMongoDatabase _database = null;
#endif
            loggersql = new ABLoggerSQL(ConfigurationManager.AppSettings["loggerSQLConnectionString"], username, application, module, database);

            string mongoConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"];
            string LoggerSQLCollectionName = ABLoggerSQL.LoggerSQLCollectionName;

#if NETFRAMEWORK
            MongoServer server = (new MongoClient(mongoConnectionString)).GetServer();
            _database = server.GetDatabase(MongoUrl.Create(mongoConnectionString).DatabaseName);
            _loggerSQL = _database.GetCollection<LoggerSQL>(LoggerSQLCollectionName);
#else
            MongoClient client = new MongoClient(mongoConnectionString);
            _database = client.GetDatabase(MongoUrl.Create(mongoConnectionString).DatabaseName);
            _loggerSQL = _database.GetCollection<LoggerSQL>(LoggerSQLCollectionName);
#endif
        }

        [Test]
        public void Log1()
        {
            string whereid = "xx=\"111\"";

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
                loggersql.Remove(log._idstring);

            string id = loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, (Nullable<DateTime>)null);

            Assert.That(id, Is.Not.Empty);

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
                loggersql.Remove(log._idstring);
        }

        [Test]
        public void Remove1()
        {
            string whereid = "xx=\"111\"";

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
                loggersql.Remove(log._idstring);

            string id = loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, (Nullable<DateTime>)null);

            bool actual = loggersql.Remove(id);

            Assert.That(actual, Is.EqualTo(true));
        }

        [Test]
        public void Remove2()
        {
            bool actual = loggersql.Remove("xxx");

            Assert.That(actual, Is.EqualTo(false));
        }


        [Test]
        public void UpdateSqlAction1()
        {
            string whereid = "xx=\"111\"";
            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
                loggersql.Remove(log._idstring);

            string id = loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, (Nullable<DateTime>)null);

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
            {
                bool actual = loggersql.UpdateSqlAction(log._idstring, ABLoggerSQL.Action.INSERT);
                Assert.That(actual, Is.EqualTo(true));
            }

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
            {
                string actual = log.loggersql_sqlaction;
                Assert.That(actual, Is.EqualTo(ABLoggerSQL.Action.INSERT.ToString()));
            }

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
                loggersql.Remove(log._idstring);
        }


        [Test]
        public void UpdateExpirationDate1()
        {
            string whereid = "xx=\"111\"";
            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
                loggersql.Remove(log._idstring);

            string id = loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, (Nullable<DateTime>)null);

            DateTime now = DateTime.UtcNow.AddMonths(-1);
            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
            {
                bool actual = loggersql.UpdateExpirationDate(log._idstring, now);
                Assert.That(actual, Is.EqualTo(true));
            }

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
            {
                DateTime actual = (DateTime)log.loggersql_expirationdate;
                Assert.That(actual, Is.EqualTo(now).Within(1).Seconds);
            }

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
                loggersql.Remove(log._idstring);
        }


        [Test]
        public void UpdateText1()
        {
            string whereid = "xx=\"111\"";
            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
                loggersql.Remove(log._idstring);

            string id = loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, "test1", (Nullable<DateTime>)null);

            string text = "test2";
            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
            {
                bool actual = loggersql.UpdateText(log._idstring, text);
                Assert.That(actual, Is.EqualTo(true));
            }

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
            {
                string actual = log.loggersql_text;
                Assert.That(actual, Is.EqualTo(text));
            }

            foreach (LoggerSQL log in loggersql.GetLogs("table01", whereid))
                loggersql.Remove(log._idstring);
        }

        [Test]
        public void GetLogs1()
        {
            string whereid = "xx=\"111\"";

            IEnumerable<LoggerSQL> loggersqlA = loggersql.GetLogs(r => r.loggersql_whereid == whereid).ToList();
            int loggersqlAc = loggersqlA.Count();

            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, (Nullable<DateTime>)null);
            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, (Nullable<DateTime>)null);

            IEnumerable<LoggerSQL> loggersqlB = loggersql.GetLogs(r => r.loggersql_whereid == whereid).ToList();
            int loggersqlBc = loggersqlB.Count();

            Assert.That(loggersqlBc, Is.GreaterThan(0));

            Assert.That(loggersqlAc + 2, Is.EqualTo(loggersqlBc));
        }

        [Test]
        public void GetLogs2()
        {
            string whereid = "xx=\"111\"";

            IEnumerable<LoggerSQL> loggersqlA = loggersql.GetLogs("table01", whereid).ToList();
            int loggersqlAc = loggersqlA.Count();

            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, (Nullable<DateTime>)null);
            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, (Nullable<DateTime>)null);

            IEnumerable<LoggerSQL> loggersqlB = loggersql.GetLogs("table01", whereid).ToList();
            int loggersqlBc = loggersqlB.Count();

            Assert.That(loggersqlBc, Is.GreaterThan(0));

            Assert.That(loggersqlAc + 2, Is.EqualTo(loggersqlBc));
        }

        [Test]
        public void Purge_PurgeFull1()
        {
            string whereid = "xx=\"111\"";

#if NETFRAMEWORK
            _loggerSQL.RemoveAll();
#else
            _loggerSQL.DeleteMany(FilterDefinition<LoggerSQL>.Empty);
#endif

            Assert.That(loggersql.GetLogs(r => r._idstring != null).Count(), Is.EqualTo(0));

            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, DateTime.Now.AddDays(+30));
            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, DateTime.Now.AddDays(+30));

            //fake all datetime
#if NETFRAMEWORK
            foreach (LoggerSQL log in _loggerSQL.FindAll())
            {
                _loggerSQL.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", log._id),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggersql_datetime", DateTime.Now.AddDays(-30))
                });
            }
#else
            List<LoggerSQL> allLogs = _loggerSQL.Find(Builders<LoggerSQL>.Filter.Empty).ToList();
            foreach (LoggerSQL log in allLogs)
            {
                FilterDefinition<LoggerSQL> filter = Builders<LoggerSQL>.Filter.Eq("_id", log._id);
                UpdateDefinition<LoggerSQL> update = Builders<LoggerSQL>.Update.Set("loggersql_datetime", DateTime.Now.AddDays(-30));
                _loggerSQL.FindOneAndUpdate(
                    filter,
                    update,
                    new FindOneAndUpdateOptions<LoggerSQL>
                    {
                        ReturnDocument = ReturnDocument.After
                    });
            }
#endif

            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, DateTime.Now.AddDays(+30));
            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, DateTime.Now.AddDays(-10));

#if NETFRAMEWORK
            Assert.That(_loggerSQL.Count(), Is.EqualTo(4));
#else
            Assert.That(_loggerSQL.EstimatedDocumentCount(), Is.EqualTo(4));
#endif

            loggersql.Purge();

#if NETFRAMEWORK
            Assert.That(_loggerSQL.Count(), Is.EqualTo(3));
#else
            Assert.That(_loggerSQL.EstimatedDocumentCount(), Is.EqualTo(3));
#endif

            loggersql.PurgeFull(-40);

#if NETFRAMEWORK
            Assert.That(_loggerSQL.Count(), Is.EqualTo(3));
#else
            Assert.That(_loggerSQL.EstimatedDocumentCount(), Is.EqualTo(3));
#endif

            loggersql.PurgeFull(-10);

#if NETFRAMEWORK
            Assert.That(_loggerSQL.Count(), Is.EqualTo(1));
#else
            Assert.That(_loggerSQL.EstimatedDocumentCount(), Is.EqualTo(1));
#endif
        }

        [Test]
        public void GenerateInsertQuery1()
        {
            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = ConfigurationManager.AppSettings["abloggertestConnectionString"];

            //insert new blog
            try
            {
                if (sqlConnection != null)
                {
                    if (sqlConnection.State == ConnectionState.Closed || sqlConnection.State == ConnectionState.Broken)
                        sqlConnection.Open();

                    if (sqlConnection.State == ConnectionState.Open)
                    {
                        if (sqlConnection != null && sqlConnection.State != ConnectionState.Closed)
                        {
                            SqlCommand sql_cm1 = null;

                            sql_cm1 = new SqlCommand();
                            sql_cm1.Connection = sqlConnection;
                            sql_cm1.CommandType = CommandType.Text;
                            sql_cm1.CommandText = @"INSERT INTO blogs
                                    (blogs_title, blogs_description) VALUES
                                    (@blogs_title, @blogs_description)";
                            sql_cm1.Parameters.Add("@blogs_title", SqlDbType.VarChar, 64).Value = "Blog1";
                            sql_cm1.Parameters.Add("@blogs_description", SqlDbType.VarChar, 64).Value = "Description";
                            sql_cm1.ExecuteNonQuery();

                            sql_cm1.Dispose();
                        }
                    }
                }
            }
            catch
            {
                sqlConnection.Close();
            }

            //get blogs_id
            int blogs_id = -1;
            try
            {
                if (sqlConnection != null)
                {
                    if (sqlConnection.State == ConnectionState.Closed || sqlConnection.State == ConnectionState.Broken)
                        sqlConnection.Open();

                    if (sqlConnection.State == ConnectionState.Open)
                    {
                        if (sqlConnection != null && sqlConnection.State != ConnectionState.Closed)
                        {
                            SqlCommand sql_cm1 = null;
                            SqlDataReader sql_rd1 = null;

                            sql_cm1 = new SqlCommand();
                            sql_cm1.Connection = sqlConnection;
                            sql_cm1.CommandType = CommandType.Text;
                            sql_cm1.CommandText = @"SELECT blogs_id FROM blogs WHERE blogs_title = @blogs_title";
                            sql_cm1.Parameters.Add("@blogs_title", SqlDbType.VarChar, 64).Value = "Blog1";
                            sql_rd1 = sql_cm1.ExecuteReader();
                            if (sql_rd1.Read())
                            {
                                blogs_id = sql_rd1.GetInt32(0);
                            }
                            sql_rd1.Close();

                            sql_rd1.Dispose();
                            sql_cm1.Dispose();

                        }
                    }
                }
            }
            catch { }

            string insertquery = ABMSSQLGenerateInsert.GenerateInsertQuery(ConfigurationManager.AppSettings["abloggertestConnectionString"], "blogs", "blogs_id = " + blogs_id);

            Assert.That(insertquery, Is.EqualTo("INSERT INTO [blogs] ([blogs_id],[blogs_title],[blogs_description]) VALUES(" + blogs_id + ",'Blog1','test description')"));
        }

    }
}
