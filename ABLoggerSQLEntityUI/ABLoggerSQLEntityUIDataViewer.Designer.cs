namespace AB.Logger.UI
{
    partial class ABLoggerSQLEntityUIDataViewer
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.checkBox_selectionenabled = new System.Windows.Forms.CheckBox();
            this.button_clearAllSorting = new System.Windows.Forms.Button();
            this.button_clearAllFilters = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dataGridView_columns = new Zuby.ADGV.AdvancedDataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_columns)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.checkBox_selectionenabled);
            this.panel1.Controls.Add(this.button_clearAllSorting);
            this.panel1.Controls.Add(this.button_clearAllFilters);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(401, 37);
            this.panel1.TabIndex = 0;
            // 
            // checkBox_selectionenabled
            // 
            this.checkBox_selectionenabled.AutoSize = true;
            this.checkBox_selectionenabled.Location = new System.Drawing.Point(215, 12);
            this.checkBox_selectionenabled.Name = "checkBox_selectionenabled";
            this.checkBox_selectionenabled.Size = new System.Drawing.Size(104, 17);
            this.checkBox_selectionenabled.TabIndex = 4;
            this.checkBox_selectionenabled.Text = "Enable selection";
            this.checkBox_selectionenabled.UseVisualStyleBackColor = true;
            // 
            // button_clearAllSorting
            // 
            this.button_clearAllSorting.Location = new System.Drawing.Point(109, 8);
            this.button_clearAllSorting.Name = "button_clearAllSorting";
            this.button_clearAllSorting.Size = new System.Drawing.Size(100, 23);
            this.button_clearAllSorting.TabIndex = 3;
            this.button_clearAllSorting.Text = "Reset Sorting";
            this.button_clearAllSorting.UseVisualStyleBackColor = true;
            this.button_clearAllSorting.Click += new System.EventHandler(this.button_clearAllSorting_Click);
            // 
            // button_clearAllFilters
            // 
            this.button_clearAllFilters.Location = new System.Drawing.Point(3, 8);
            this.button_clearAllFilters.Name = "button_clearAllFilters";
            this.button_clearAllFilters.Size = new System.Drawing.Size(100, 23);
            this.button_clearAllFilters.TabIndex = 2;
            this.button_clearAllFilters.Text = "Reset Filters";
            this.button_clearAllFilters.UseVisualStyleBackColor = true;
            this.button_clearAllFilters.Click += new System.EventHandler(this.button_clearAllFilters_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.dataGridView_columns);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 37);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(401, 198);
            this.panel2.TabIndex = 1;
            // 
            // dataGridView_columns
            // 
            this.dataGridView_columns.AllowUserToAddRows = false;
            this.dataGridView_columns.AllowUserToDeleteRows = false;
            this.dataGridView_columns.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dataGridView_columns.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView_columns.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView_columns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_columns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView_columns.FilterAndSortEnabled = true;
            this.dataGridView_columns.Location = new System.Drawing.Point(0, 0);
            this.dataGridView_columns.Name = "dataGridView_columns";
            this.dataGridView_columns.ReadOnly = true;
            this.dataGridView_columns.Size = new System.Drawing.Size(401, 198);
            this.dataGridView_columns.TabIndex = 4;
            this.dataGridView_columns.SortStringChanged += new System.EventHandler(this.dataGridView_columns_SortStringChanged);
            this.dataGridView_columns.FilterStringChanged += new System.EventHandler(this.dataGridView_columns_FilterStringChanged);
            this.dataGridView_columns.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dataGridView_columns_CellFormatting);
            this.dataGridView_columns.SelectionChanged += new System.EventHandler(this.dataGridView_columns_SelectionChanged);
            // 
            // ABLoggerSQLEntityUIDataViewer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.MinimumSize = new System.Drawing.Size(250, 150);
            this.Name = "ABLoggerSQLEntityUIDataViewer";
            this.Size = new System.Drawing.Size(401, 235);
            this.Load += new System.EventHandler(this.ABLoggerSQLFreezeEntityView_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_columns)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private Zuby.ADGV.AdvancedDataGridView dataGridView_columns;
        private System.Windows.Forms.Button button_clearAllSorting;
        private System.Windows.Forms.Button button_clearAllFilters;
        private System.Windows.Forms.CheckBox checkBox_selectionenabled;
    }
}
