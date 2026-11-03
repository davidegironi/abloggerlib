using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
#if NETFRAMEWORK
using System.Data.SqlClient;
#else
using Microsoft.Data.SqlClient;
#endif
using System.Linq;
using System.Windows.Forms;
using AB.Logger.Objects;
using AB.Logger.Test;

namespace AB.Logger.UI.Test
{
    public partial class FormMain : Form
    {
        SqlConnection sqlConnection = new SqlConnection();

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            sqlConnection.ConnectionString = ConfigurationManager.AppSettings["abloggertestConnectionString"];

            button_testlogui_Click(sender, e);
        }

        private void button_testlogui_Click(object sender, EventArgs e)
        {
            //build the test database
            ABLoggerSQLEntityTest entitytest = new ABLoggerSQLEntityTest();

            //get posts_id
            int posts_id = -1;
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
                            sql_cm1.CommandText = @"SELECT posts_id FROM posts WHERE posts_title = @posts_title";
                            sql_cm1.Parameters.Add("@posts_title", SqlDbType.VarChar, 64).Value = "Post1";
                            sql_rd1 = sql_cm1.ExecuteReader();
                            if (sql_rd1.Read())
                            {
                                posts_id = sql_rd1.GetInt32(0);
                            }
                            sql_rd1.Close();

                            sql_rd1.Dispose();
                            sql_cm1.Dispose();
                        }
                    }
                }
            }
            catch { }

            ABLoggerSQL abloggersql = new ABLoggerSQL(ConfigurationManager.AppSettings["loggerSQLConnectionString"], "username", "ABLoggerSQLRef.DebugUI", "MainModule", "tst_abloggertest");

            List<LoggerSQL> logs = abloggersql.GetLogs("tst_abloggertest", "posts", ABLoggerSQLEntity.SerializeWhereId(new Dictionary<string, object>() { { "posts_id", posts_id } })).ToList();

            Dictionary<string, Func<object, string>> parseFieldValuesFunc = new Dictionary<string, Func<object, string>>()
            {
                {"blogs_id", parse_blogs_id},
                {"posts_id", parse_posts_id}
            };

            new ABLoggerSQLEntityUIDataViewerForm(
                logs.ToArray(),
                new string[] { "posts_title", "posts_email", "posts_username", "blogs_id", "posts_id" },
                new string[] { "posts_username" },
                parseFieldValuesFunc,
                true,
                true).ShowDialog();
        }

        public string parse_blogs_id(object i)
        {
            string ret = "";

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
                            sql_cm1.CommandText = @"SELECT blogs_title FROM blogs WHERE blogs_id = @blogs_id";
                            sql_cm1.Parameters.Add("@blogs_id", SqlDbType.Int).Value = int.Parse(i.ToString());
                            sql_rd1 = sql_cm1.ExecuteReader();
                            if (sql_rd1.Read())
                            {
                                ret = sql_rd1.GetString(0);
                            }
                            sql_rd1.Close();

                            sql_rd1.Dispose();
                            sql_cm1.Dispose();
                        }
                    }
                }
            }
            catch { }

            return ret;
        }

        public string parse_posts_id(object i)
        {
            string ret = "";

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
                            sql_cm1.CommandText = @"SELECT posts_title FROM posts WHERE posts_id = @posts_id";
                            sql_cm1.Parameters.Add("@posts_id", SqlDbType.Int).Value = int.Parse(i.ToString());
                            sql_rd1 = sql_cm1.ExecuteReader();
                            if (sql_rd1.Read())
                            {
                                ret = sql_rd1.GetString(0);
                            }
                            sql_rd1.Close();

                            sql_rd1.Dispose();
                            sql_cm1.Dispose();
                        }
                    }
                }
            }
            catch { }

            return ret;
        }
    }
}
