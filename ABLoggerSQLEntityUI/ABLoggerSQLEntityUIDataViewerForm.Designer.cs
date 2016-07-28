namespace AB.Logger.UI
{
    partial class ABLoggerSQLEntityUIDataViewerForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.abLoggerSQLUIDataViewer_main = new AB.Logger.UI.ABLoggerSQLEntityUIDataViewer();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button_close = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.abLoggerSQLUIDataViewer_main);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(434, 228);
            this.panel1.TabIndex = 0;
            // 
            // abLoggerSQLUIDataViewer_main
            // 
            this.abLoggerSQLUIDataViewer_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.abLoggerSQLUIDataViewer_main.Location = new System.Drawing.Point(0, 0);
            this.abLoggerSQLUIDataViewer_main.MinimumSize = new System.Drawing.Size(250, 150);
            this.abLoggerSQLUIDataViewer_main.Name = "abLoggerSQLUIDataViewer_main";
            this.abLoggerSQLUIDataViewer_main.Size = new System.Drawing.Size(434, 228);
            this.abLoggerSQLUIDataViewer_main.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.button_close);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 228);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(434, 34);
            this.panel2.TabIndex = 1;
            // 
            // button_close
            // 
            this.button_close.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.button_close.Location = new System.Drawing.Point(351, 5);
            this.button_close.Name = "button_close";
            this.button_close.Size = new System.Drawing.Size(75, 23);
            this.button_close.TabIndex = 0;
            this.button_close.Text = "Close";
            this.button_close.UseVisualStyleBackColor = true;
            this.button_close.Click += new System.EventHandler(this.button_close_Click);
            // 
            // ABLoggerSQLUIDataViewerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 262);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(450, 300);
            this.Name = "ABLoggerSQLUIDataViewerForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "LoggerSQL DataViewer";
            this.Load += new System.EventHandler(this.ABLoggerSQLUIDataViewerForm_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button button_close;
        private ABLoggerSQLEntityUIDataViewer abLoggerSQLUIDataViewer_main;
    }
}