using AB.Logger.Helpers;
using AB.Logger.Objects;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;

namespace AB.Logger.Test
{
    [TestFixture]
    public class ABLoggerSQLTest
    {
        private ABLoggerSQL loggersql = null;
        private MongoCollection<LoggerSQL> _loggerSQL = null;

        private string database = "tst_abloggertest";

#pragma warning disable
        public ABLoggerSQLTest()
        {
            //build test data
            string username = "username";
            string application = "ABLoggerSQL.Test";
            string module = "MainModule";

            loggersql = new ABLoggerSQL(ConfigurationManager.AppSettings["loggerSQLConnectionString"], username, application, module, database);

            MongoServer loggerevents_server = (new MongoClient(ConfigurationManager.AppSettings["loggerSQLConnectionString"])).GetServer();
            MongoDatabase loggerevents_database = loggerevents_server.GetDatabase(MongoUrl.Create(ConfigurationManager.AppSettings["loggerSQLConnectionString"]).DatabaseName);
            _loggerSQL = loggerevents_database.GetCollection<LoggerSQL>(ABLoggerSQL.LoggerSQLCollectionName);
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

            Assert.IsTrue(actual);
        }

        [Test]
        public void Remove2()
        {
            bool actual = loggersql.Remove("xxx");

            Assert.IsFalse(actual);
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
                Assert.IsTrue(actual);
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
                Assert.IsTrue(actual);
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
                Assert.IsTrue(actual);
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

            _loggerSQL.RemoveAll();

            Assert.That(loggersql.GetLogs(r => r._idstring != null).Count(), Is.EqualTo(0));

            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, DateTime.Now.AddDays(+30));
            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, DateTime.Now.AddDays(+30));
            //fake all datetime
            foreach (LoggerSQL log in _loggerSQL.FindAll())
            {
                _loggerSQL.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", log._id),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggersql_datetime", DateTime.Now.AddDays(-30))
                });
            }

            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, DateTime.Now.AddDays(+30));
            loggersql.Log(ABLoggerSQL.Action.UPDATE, "table01", whereid, null, null, null, null, DateTime.Now.AddDays(-10));

            Assert.That(_loggerSQL.Count(), Is.EqualTo(4));

            loggersql.Purge();

            Assert.That(_loggerSQL.Count(), Is.EqualTo(3));

            loggersql.PurgeFull(-40);

            Assert.That(_loggerSQL.Count(), Is.EqualTo(3));

            loggersql.PurgeFull(-30);

            Assert.That(_loggerSQL.Count(), Is.EqualTo(1));
        }

        [Test]
        public void GenerateInsertQuery1()
        {
            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = ConfigurationManager.AppSettings["tst_abloggertestConnectionString"];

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
                                    (blogs_title) VALUES
                                    (@blogs_title)";
                            sql_cm1.Parameters.Add("@blogs_title", SqlDbType.VarChar, 64).Value = "Blog1";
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

            string insertquery = ABMSSQLGenerateInsert.GenerateInsertQuery(ConfigurationManager.AppSettings["tst_abloggertestConnectionString"], "blogs", "blogs_id = " + blogs_id);

            Assert.That(insertquery, Is.EqualTo("INSERT INTO [blogs] ([blogs_id],[blogs_title],[blogs_description]) VALUES(" + blogs_id + ",'Blog1','test description')"));
        }

    }
}
