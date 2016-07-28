#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Linq;
using System.Collections.Generic;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using AB.Logger.Objects;

namespace AB.Logger.UI
{
    public partial class ABLoggerSQLEntityUIDataViewer : UserControl
    {
        private BindingSource bindingSourceColumns = new BindingSource();
        private DataTable dataTableColumns = new DataTable();
        
        private class VLoggerSQLColumns
        {
            public string application { get; set; }
            public string module { get; set; }
            public string username { get; set; }
            public string sqlaction { get; set; }
            public DateTime datetime { get; set; }
            public IDictionary<string, object> columns { get; set; }
            public string text { get; set; }
        }
        
        public ABLoggerSQLEntityUIDataViewer()
        {
            InitializeComponent();
        }
        
        private void ABLoggerSQLFreezeEntityView_Load(object sender, EventArgs e)
        {
            dataGridView_columns.DataSource = bindingSourceColumns;
            dataGridView_columns.RowHeadersWidth = 25;
        }
        
        /// <summary>
        /// Filter a Dictionary List including keys
        /// </summary>
        /// <param name="o"></param>
        /// <param name="includeKeys"></param>
        /// <returns></returns>
        private static IList<IDictionary<string, object>> FilterObjectsInclude(IDictionary<string, object>[] o, string[] includeKeys)
        {
            //get all keys
            List<string> keys = new List<string>();
            foreach (Dictionary<string, object> item in o)
            {
                foreach (KeyValuePair<string, Object> entry in item)
                {
                    if (!keys.Contains(entry.Key))
                        keys.Add(entry.Key);
                }
            }

            keys.RemoveAll(x => includeKeys.Contains(x));

            try
            {
                keys.ForEach(l => o.ToList().ForEach(q => q.Remove(l)));
            }
            catch { }

            return o;
        }

        /// <summary>
        /// Filter a Dictionary including keys
        /// </summary>
        /// <param name="o"></param>
        /// <param name="includeKeys"></param>
        /// <returns></returns>
        private static IDictionary<string, object> FilterObjectInclude(IDictionary<string, object> o, string[] includeKeys)
        {
            //get all keys
            List<string> keys = new List<string>();
            foreach (KeyValuePair<string, Object> entry in o)
            {
                if (!keys.Contains(entry.Key))
                    keys.Add(entry.Key);
            }

            keys.RemoveAll(x => includeKeys.Contains(x));

            try
            {
                keys.ForEach(l => o.Remove(l));
            }
            catch { }

            return o;
        }

        /// <summary>
        /// Filter a Dictionary List excluding keys
        /// </summary>
        /// <param name="o"></param>
        /// <param name="excludeKeys"></param>
        /// <returns></returns>
        private static IList<IDictionary<string, object>> FilterObjectsExclude(IDictionary<string, object>[] o, string[] excludeKeys)
        {
            try
            {
                excludeKeys.ToList().ForEach(l => o.ToList().ForEach(q => q.Remove(l)));
            }
            catch { }

            return o;
        }

        /// <summary>
        /// Filter a Dictionary excluding keys
        /// </summary>
        /// <param name="o"></param>
        /// <param name="excludeKeys"></param>
        /// <returns></returns>
        private static IDictionary<string, object> FilterObjectExclude(IDictionary<string, object> o, string[] excludeKeys)
        {
            try
            {
                excludeKeys.ToList().ForEach(l => o.Remove(l));
            }
            catch { }

            return o;
        }

        /// <summary>
        /// Load logs and eventually filter columns to display
        /// </summary>
        /// <param name="logs"></param>
        /// <param name="filerIncludedColumns"></param>
        /// <param name="filerExcludedColumns"></param>
        /// <param name="parseFieldValuesFunc"></param>
        /// <param name="displayApplicationAndModuleColumns"></param>
        /// <param name="displayUsernameColumn"></param>
        public void LoadData(LoggerSQL[] logs, string[] filerIncludedColumns, string[] filerExcludedColumns, IDictionary<string, Func<object, string>> parseFieldValuesFunc, bool displayApplicationAndModuleColumns, bool displayUsernameColumn)
        {
            List<VLoggerSQLColumns> itemsColumns = new List<VLoggerSQLColumns>();

            //convert LoggerSQL to view model
            bool hastext = false;
            foreach (LoggerSQL log in logs.ToList())
            {
                VLoggerSQLColumns itemColumn = new VLoggerSQLColumns();

                itemColumn.application = log.loggersql_application;
                itemColumn.module = log.loggersql_module;
                itemColumn.username = log.loggersql_username;
                itemColumn.sqlaction = log.loggersql_sqlaction;
                itemColumn.datetime = log.loggersql_datetime;
                
                //deserialize items
                IDictionary<string, object> items = ABLoggerSQLEntity.DeserializeFreezeEntityToDictionary(log.loggersql_freezeentity);
                if (items != null)
                {
                    //filter items
                    if (filerIncludedColumns != null && filerIncludedColumns.Count() > 0)
                    {
                        items = FilterObjectInclude(items, filerIncludedColumns);
                    }
                    if (filerExcludedColumns != null && filerExcludedColumns.Count() > 0)
                    {
                        items = FilterObjectExclude(items, filerExcludedColumns);
                    }
                }
                var keys = new List<string>(items.Keys);
                foreach (string key in keys)
                {
                    string value = (items[key] != null ? items[key].ToString() : "");
                    //try to reparse data
                    if (parseFieldValuesFunc != null)
                    {
                        Func<object, string> func = parseFieldValuesFunc.FirstOrDefault(r => r.Key == key).Value;
                        if (func != null)
                        {
                            try
                            {
                                items[key] = func(value);
                            }
                            catch { }
                        }
                    }
                }
                //add columns
                itemColumn.columns = items;

                //add text
                if(!String.IsNullOrEmpty(log.loggersql_text))
                {
                    itemColumn.text = log.loggersql_text;
                    hastext = true;
                }

                itemsColumns.Add(itemColumn);
            }

            //build the view datatable
            dataTableColumns = new DataTable();

            //add columns
            if (displayApplicationAndModuleColumns)
            {
                dataTableColumns.Columns.Add(new DataColumn("LOG Application", typeof(string)));
                dataTableColumns.Columns.Add(new DataColumn("LOG Module", typeof(string)));
            }
            if (displayUsernameColumn)
            {
                dataTableColumns.Columns.Add(new DataColumn("LOG Username", typeof(string)));
            }
            dataTableColumns.Columns.Add(new DataColumn("LOG SQL Action", typeof(string)));
            dataTableColumns.Columns.Add(new DataColumn("LOG SQL Datetime", typeof(string)));
            foreach (VLoggerSQLColumns i in itemsColumns)
            {
                if (i.columns != null)
                {
                    foreach (KeyValuePair<string, Object> entry in i.columns)
                    {
                        if (!dataTableColumns.Columns.Contains(entry.Key))
                            dataTableColumns.Columns.Add(new DataColumn(entry.Key, typeof(string)));
                    }
                }
            }
            if (hastext)
            {
                dataTableColumns.Columns.Add(new DataColumn("LOG Text", typeof(string)));
            }

            //add rows
            foreach (VLoggerSQLColumns i in itemsColumns)
            {
                DataRow dr = dataTableColumns.NewRow();
                if (displayApplicationAndModuleColumns)
                {
                    dr["LOG Application"] = i.application.ToString();
                    dr["LOG Module"] = i.module.ToString();
                }
                if (displayUsernameColumn)
                {
                    dr["LOG Username"] = i.username.ToString();
                }
                dr["LOG SQL Action"] = i.sqlaction.ToString();
                dr["LOG SQL Datetime"] = String.Format("{0:yyyy-MM-dd HH:mm:ss.fff}", i.datetime);
                if (i.columns != null)
                {
                    foreach (DataColumn dc in dataTableColumns.Columns)
                    {
                        foreach (KeyValuePair<string, Object> entry in i.columns)
                        {
                            if (entry.Key == dc.Caption)
                            {
                                dr[dc] = (entry.Value != null ? entry.Value.ToString() : "");
                            }
                        }
                    }
                }
                if (hastext)
                {
                    if (!String.IsNullOrEmpty(i.text))
                    {
                        dr["LOG Text"] = i.text.ToString();
                    }
                }
                dataTableColumns.Rows.Add(dr);
            }

            //attach datasource to the bindingsource
            bindingSourceColumns.DataSource = dataTableColumns;

            //set default sort
            dataGridView_columns.SortDESC(dataGridView_columns.Columns["LOG SQL Datetime"]);
        }

        private void dataGridView_columns_FilterStringChanged(object sender, EventArgs e)
        {
            bindingSourceColumns.Filter = dataGridView_columns.FilterString;
        }

        private void dataGridView_columns_SortStringChanged(object sender, EventArgs e)
        {
            bindingSourceColumns.Sort = dataGridView_columns.SortString;
        }

        private void button_clearAllFilters_Click(object sender, EventArgs e)
        {
            dataGridView_columns.CleanFilter();
        }

        private void button_clearAllSorting_Click(object sender, EventArgs e)
        {
            dataGridView_columns.CleanSort();
            dataGridView_columns.SortDESC(dataGridView_columns.Columns["LOG SQL Datetime"]);
        }
        
        private void dataGridView_columns_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if(e.RowIndex > 0)
            {
                if (dataGridView_columns.Columns[e.ColumnIndex].Name != "LOG Application" &&
                    dataGridView_columns.Columns[e.ColumnIndex].Name != "LOG Module" &&
                    dataGridView_columns.Columns[e.ColumnIndex].Name != "LOG Username" &&
                    dataGridView_columns.Columns[e.ColumnIndex].Name != "LOG SQL Action" &&
                    dataGridView_columns.Columns[e.ColumnIndex].Name != "LOG SQL Datetime" &&
                    dataGridView_columns.Columns[e.ColumnIndex].Name != "LOG Text")
                {
                    if(dataGridView_columns.Rows[e.RowIndex].Cells[e.ColumnIndex].Value.ToString().CompareTo(dataGridView_columns.Rows[e.RowIndex-1].Cells[e.ColumnIndex].Value.ToString()) != 0)
                    {
                        e.CellStyle.BackColor = Color.Salmon;
                    }
                }
            }
        }

        private void dataGridView_columns_SelectionChanged(object sender, EventArgs e)
        {
            if(!checkBox_selectionenabled.Checked)
                this.dataGridView_columns.ClearSelection();
        }

    }
}
