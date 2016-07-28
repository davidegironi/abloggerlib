#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using AB.Logger.Objects;

namespace AB.Logger.UI
{
    public partial class ABLoggerSQLEntityUIDataViewerForm : Form
    {
        private LoggerSQL[] logs = null;
        private string[] filerIncludedColumns = null;
        private string[] filerExcludedColumns = null;
        private IDictionary<string, Func<object, string>> parseFieldValuesFunc = null;
        private bool displayApplicationAndModuleColumns = false;
        private bool displayUsernameColumn = false;

        public ABLoggerSQLEntityUIDataViewerForm(LoggerSQL[] logs, string[] filerIncludedColumns, string[] filerExcludedColumns, IDictionary<string, Func<object, string>> parseFieldValuesFunc, bool displayApplicationAndModuleColumns, bool displayUsernameColumn)
        {
            InitializeComponent();

            this.logs = logs;
            this.filerIncludedColumns = filerIncludedColumns;
            this.filerExcludedColumns = filerExcludedColumns;
            this.parseFieldValuesFunc = parseFieldValuesFunc;
            this.displayApplicationAndModuleColumns = displayApplicationAndModuleColumns;
            this.displayUsernameColumn = displayUsernameColumn;
        }
        
        private void button_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ABLoggerSQLUIDataViewerForm_Load(object sender, EventArgs e)
        {
            abLoggerSQLUIDataViewer_main.LoadData(logs, filerIncludedColumns, filerExcludedColumns, parseFieldValuesFunc, displayApplicationAndModuleColumns, displayUsernameColumn);
        }
    }
}
