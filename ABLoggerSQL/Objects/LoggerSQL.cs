#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using MongoDB.Bson;

namespace AB.Logger.Objects
{

    /// <summary>
    /// LoggerSQL record
    /// </summary>
    public class LoggerSQL
    {
        public ObjectId _id { get; set; }

        public string _idstring { get; set; }
        
        public string loggersql_username { get; set; }
        public DateTime loggersql_datetime { get; set; }

        public string loggersql_sqlaction { get; set; }

        public string loggersql_application { get; set; }
        public string loggersql_module { get; set; }

        public string loggersql_database { get; set; }
        public string loggersql_table { get; set; }

        public string loggersql_whereid { get; set; }

        public string loggersql_freezequery { get; set; }
        public string loggersql_query { get; set; }

        public string loggersql_freezeentity { get; set; }

        public string loggersql_text { get; set; }

        public Nullable<DateTime> loggersql_expirationdate { get; set; }
    }
}
