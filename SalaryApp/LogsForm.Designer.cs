namespace SalaryApp
{
    partial class LogsForm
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
            rtbLogs = new RichTextBox();
            btnRefresh = new Button();
            lblCheckSingleton = new Label();
            SuspendLayout();
            // 
            // rtbLogs
            // 
            rtbLogs.Location = new Point(12, 12);
            rtbLogs.Name = "rtbLogs";
            rtbLogs.Size = new Size(776, 179);
            rtbLogs.TabIndex = 0;
            rtbLogs.Text = "";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(31, 225);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(114, 23);
            btnRefresh.TabIndex = 1;
            btnRefresh.Text = "\"Оновити логи\"";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // lblCheckSingleton
            // 
            lblCheckSingleton.AutoSize = true;
            lblCheckSingleton.Location = new Point(166, 229);
            lblCheckSingleton.Name = "lblCheckSingleton";
            lblCheckSingleton.Size = new Size(38, 15);
            lblCheckSingleton.TabIndex = 2;
            lblCheckSingleton.Text = "label1";
            // 
            // LogsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblCheckSingleton);
            Controls.Add(btnRefresh);
            Controls.Add(rtbLogs);
            Name = "LogsForm";
            Text = "LogsForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox rtbLogs;
        private Button btnRefresh;
        private Label lblCheckSingleton;
    }
}