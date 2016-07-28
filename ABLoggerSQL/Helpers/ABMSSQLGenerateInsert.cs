#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace AB.Logger.Helpers
{
    public class ABMSSQLGenerateInsert
    {
        private SqlConnection sqlConnection = null;


        /// <summary>
        /// Constructors
        /// </summary>
        public ABMSSQLGenerateInsert()
        {
        }
        public ABMSSQLGenerateInsert(SqlConnection sqlConnection)
        {
            this.sqlConnection = sqlConnection;
        }
        public ABMSSQLGenerateInsert(string sqlConnectionString)
        {
            sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = sqlConnectionString;
        }


        /// <summary>
        /// Generate a SQL INSERT script for a given table and where conditions
        /// </summary>
        /// <param name="sqlConnection"></param>
        /// <param name="tableName"></param>
        /// <param name="whereClause"></param>
        /// <returns></returns>
        private static string GenerateInsertQuery(SqlConnection sqlConnection, string tableName, string whereClause)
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
                            sql_cm1.CommandText = @"

            /*
            Copyright (c) 2013 AvioBrain
                                Davide Gironi
            References:
                Procedure: sp_generate_inserts (Build 22) (Copyright © 2002 Narayana Vyas Kondreddi. All rights reserved.)
            */

            BEGIN TRANSACTION

            SET NOCOUNT ON

            -- DECLARE @TableName NVARCHAR(511);
            -- DECLARE @Where varchar(800);

            --Variable declarations
            DECLARE	@Column_ID int, 		
		            @Column_List varchar(8000), 
		            @Column_Name varchar(128),
		            @Data_Type varchar(128), 
		            @Actual_Values varchar(8000)

            --Variable Initialization
            SET @Column_ID = 0
            SET @Column_List = ''
            SET @Column_Name = ''
            SET @Data_Type = ''
            SET @Actual_Values = ''

            SELECT	@Column_ID = MIN(ORDINAL_POSITION) 	
            FROM	INFORMATION_SCHEMA.COLUMNS (NOLOCK) 
            WHERE 	TABLE_NAME = @TableName

            --Loop through all the columns of the table, to get the column names and their data types
            WHILE @Column_ID IS NOT NULL
            BEGIN
	            SELECT 	@Column_Name = QUOTENAME(COLUMN_NAME), 
	            @Data_Type = DATA_TYPE 
	            FROM 	INFORMATION_SCHEMA.COLUMNS (NOLOCK) 
	            WHERE 	ORDINAL_POSITION = @Column_ID AND 
	            TABLE_NAME = @TableName
	
	            SET @Actual_Values = @Actual_Values  +
	            CASE 
		            WHEN @Data_Type IN ('char','varchar','nchar','nvarchar') 
			            THEN 
				            'COALESCE('''''''' + REPLACE(RTRIM(' + @Column_Name + '),'''''''','''''''''''')+'''''''',''NULL'')'
		            WHEN @Data_Type IN ('datetime','smalldatetime') 
			            THEN 
				            'COALESCE('''''''' + RTRIM(CONVERT(char,' + @Column_Name + ',109))+'''''''',''NULL'')'
		            WHEN @Data_Type IN ('uniqueidentifier') 
			            THEN  
				            'COALESCE('''''''' + REPLACE(CONVERT(char(255),RTRIM(' + @Column_Name + ')),'''''''','''''''''''')+'''''''',''NULL'')'
		            WHEN @Data_Type IN ('text','ntext') 
			            THEN  
				            'COALESCE('''''''' + REPLACE(LTRIM(RTRIM(CONVERT(char(8000),' + @Column_Name + '))),'''''''','''''''''''')+'''''''',''NULL'')'					
		            WHEN @Data_Type IN ('binary','varbinary') 
			            THEN  
				            'COALESCE(RTRIM(CONVERT(char,' + 'CONVERT(int,' + @Column_Name + '))),''NULL'')'  
		            WHEN @Data_Type IN ('timestamp','rowversion') 
			            THEN  
				            'COALESCE(RTRIM(CONVERT(char,' + 'CONVERT(int,' + @Column_Name + '))),''NULL'')'  
		            WHEN @Data_Type IN ('float','real','money','smallmoney')
			            THEN
				            'COALESCE(LTRIM(RTRIM(' + 'CONVERT(char, ' +  @Column_Name  + ',2)' + ')),''NULL'')' 
		            ELSE 
			            'COALESCE(LTRIM(RTRIM(' + 'CONVERT(char, ' +  @Column_Name  + ')' + ')),''NULL'')' 
	            END   + '+' +  ''',''' + ' + '
	
	            --Generating the column list for the INSERT statement
	            SET @Column_List = @Column_List +  @Column_Name + ','	

	            SKIP_LOOP: --The label used in GOTO

	            SELECT 	@Column_ID = MIN(ORDINAL_POSITION) 
	            FROM 	INFORMATION_SCHEMA.COLUMNS (NOLOCK) 
	            WHERE 	TABLE_NAME = @TableName AND 
	            ORDINAL_POSITION > @Column_ID
	
            --Loop ends here!
            END

            --To get rid of the extra characters that got concatenated during the last run through the loop
            SET @Column_List = LEFT(@Column_List,len(@Column_List) - 1)
            SET @Actual_Values = LEFT(@Actual_Values,len(@Actual_Values) - 6)

            SET @Actual_Values = 
	            'SELECT ' +
	            '''' + RTRIM('INSERT INTO ' + '[' + RTRIM(COALESCE(@TableName,@TableName)) + ']') + 
	            ' ''+' + '''(' + RTRIM(@Column_List) +  '''+' + ''')''' + 
	            ' +'' VALUES(''+ ' +  @Actual_Values  + '+'')''' + ' ' + 
	            ' FROM ' + '[' + rtrim(@TableName) + '] ' + CASE WHEN @Where IS NULL THEN '' ELSE ' WHERE ' + LTRIM(RTRIM(@Where)) END
	
            EXEC (@Actual_Values)

            SET NOCOUNT OFF

            COMMIT TRANSACTION
            ";

                            sql_cm1.Parameters.Add("@TableName", SqlDbType.VarChar).Value = tableName;
                            sql_cm1.Parameters.Add("@Where", SqlDbType.VarChar).Value = whereClause;

                            sql_rd1 = sql_cm1.ExecuteReader();
                            if (sql_rd1.Read())
                            {
                                ret = sql_rd1.GetString(0);
                            }
                        }
                    }
                }
            }
            catch
            {
                sqlConnection.Close();
            }

            return ret;
        }
        public static string GenerateInsertQuery(string sqlConnectionString, string tableName, string whereClause)
        {
            SqlConnection sqlConnection = new SqlConnection();
            sqlConnection.ConnectionString = sqlConnectionString;

            return GenerateInsertQuery(sqlConnection, tableName, whereClause);
        }
        public string GenerateInsertQuery(string tableName, string whereClause)
        {
            return GenerateInsertQuery(this.sqlConnection, tableName, whereClause);
        }

    }
}
