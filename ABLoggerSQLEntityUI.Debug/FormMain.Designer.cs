namespace AB.Logger.UI.Test
{
    partial class FormMain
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
            this.button_testlogui = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // button_testlogui
            // 
            this.button_testlogui.Location = new System.Drawing.Point(12, 12);
            this.button_testlogui.Name = "button_testlogui";
            this.button_testlogui.Size = new System.Drawing.Size(75, 23);
            this.button_testlogui.TabIndex = 0;
            this.button_testlogui.Text = "Test Log";
            this.button_testlogui.UseVisualStyleBackColor = true;
            this.button_testlogui.Click += new System.EventHandler(this.button_testlogui_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 562);
            this.Controls.Add(this.button_testlogui);
            this.Name = "FormMain";
            this.Text = "Form Test";
            this.Load += new System.EventHandler(this.FormMain_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button button_testlogui;

    }
}

