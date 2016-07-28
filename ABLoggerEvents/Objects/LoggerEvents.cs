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
    /// LoggerEvents record
    /// </summary>
    public class LoggerEvents
    {
        public ObjectId _id { get; set; }

        public string _idstring { get; set; }

        public string loggerevents_username { get; set; }
        public DateTime loggerevents_datetime { get; set; }

        public string loggerevents_level { get; set; }

        public string loggerevents_application { get; set; }
        public string loggerevents_module { get; set; }

        public string loggerevents_event { get; set; }

        public string loggerevents_text { get; set; }

        public Nullable<DateTime> loggerevents_expirationdate { get; set; }
    }
}
