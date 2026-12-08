namespace SalaryApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtName = new TextBox();
            label1 = new Label();
            txtPosition = new TextBox();
            numRate = new NumericUpDown();
            numTotalDays = new NumericUpDown();
            numWorkedDays = new NumericUpDown();
            numBonus = new NumericUpDown();
            btnAdd = new Button();
            btnSaveReport = new Button();
            btnOpenLogs = new Button();
            rtbReport = new RichTextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)numRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTotalDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numWorkedDays).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numBonus).BeginInit();
            SuspendLayout();
            // 
            // txtName
            // 
            txtName.Location = new Point(12, 27);
            txtName.Name = "txtName";
            txtName.Size = new Size(106, 23);
            txtName.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(106, 15);
            label1.TabIndex = 1;
            label1.Text = "ПІБ співробітника";
            // 
            // txtPosition
            // 
            txtPosition.Location = new Point(124, 27);
            txtPosition.Name = "txtPosition";
            txtPosition.Size = new Size(106, 23);
            txtPosition.TabIndex = 2;
            // 
            // numRate
            // 
            numRate.Location = new Point(12, 71);
            numRate.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            numRate.Name = "numRate";
            numRate.Size = new Size(120, 23);
            numRate.TabIndex = 3;
            numRate.Value = new decimal(new int[] { 15000, 0, 0, 0 });
            // 
            // numTotalDays
            // 
            numTotalDays.Location = new Point(12, 115);
            numTotalDays.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            numTotalDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTotalDays.Name = "numTotalDays";
            numTotalDays.Size = new Size(120, 23);
            numTotalDays.TabIndex = 4;
            numTotalDays.Value = new decimal(new int[] { 22, 0, 0, 0 });
            // 
            // numWorkedDays
            // 
            numWorkedDays.Location = new Point(12, 159);
            numWorkedDays.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            numWorkedDays.Name = "numWorkedDays";
            numWorkedDays.Size = new Size(120, 23);
            numWorkedDays.TabIndex = 5;
            numWorkedDays.Value = new decimal(new int[] { 22, 0, 0, 0 });
            // 
            // numBonus
            // 
            numBonus.Location = new Point(12, 203);
            numBonus.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numBonus.Name = "numBonus";
            numBonus.Size = new Size(120, 23);
            numBonus.TabIndex = 6;
            numBonus.Value = new decimal(new int[] { 100000, 0, 0, 0 });
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 232);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(192, 23);
            btnAdd.TabIndex = 7;
            btnAdd.Text = "\"Додати та розрахувати\"";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnSaveReport
            // 
            btnSaveReport.Location = new Point(12, 261);
            btnSaveReport.Name = "btnSaveReport";
            btnSaveReport.Size = new Size(192, 23);
            btnSaveReport.TabIndex = 8;
            btnSaveReport.Text = "\"Зберегти відомість у файл\"";
            btnSaveReport.UseVisualStyleBackColor = true;
            btnSaveReport.Click += btnSaveReport_Click;
            // 
            // btnOpenLogs
            // 
            btnOpenLogs.Location = new Point(12, 290);
            btnOpenLogs.Name = "btnOpenLogs";
            btnOpenLogs.Size = new Size(192, 23);
            btnOpenLogs.TabIndex = 9;
            btnOpenLogs.Text = "\"Журнал логів та БД (Форма 2)\"";
            btnOpenLogs.UseVisualStyleBackColor = true;
            btnOpenLogs.Click += btnOpenLogs_Click;
            // 
            // rtbReport
            // 
            rtbReport.Location = new Point(236, 27);
            rtbReport.Name = "rtbReport";
            rtbReport.Size = new Size(452, 286);
            rtbReport.TabIndex = 10;
            rtbReport.Text = "";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(157, 9);
            label2.Name = "label2";
            label2.Size = new Size(47, 15);
            label2.TabIndex = 11;
            label2.Text = "Посада";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 53);
            label3.Name = "label3";
            label3.Size = new Size(91, 15);
            label3.TabIndex = 12;
            label3.Text = "Місячна ставка";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(7, 97);
            label4.Name = "label4";
            label4.Size = new Size(125, 15);
            label4.TabIndex = 13;
            label4.Text = "Робочих днів у місяці";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 141);
            label5.Name = "label5";
            label5.Size = new Size(114, 15);
            label5.TabIndex = 14;
            label5.Text = "Відпрацьовано днів";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(48, 185);
            label6.Name = "label6";
            label6.Size = new Size(47, 15);
            label6.TabIndex = 15;
            label6.Text = "Премія";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(rtbReport);
            Controls.Add(btnOpenLogs);
            Controls.Add(btnSaveReport);
            Controls.Add(btnAdd);
            Controls.Add(numBonus);
            Controls.Add(numWorkedDays);
            Controls.Add(numTotalDays);
            Controls.Add(numRate);
            Controls.Add(txtPosition);
            Controls.Add(label1);
            Controls.Add(txtName);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)numRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTotalDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)numWorkedDays).EndInit();
            ((System.ComponentModel.ISupportInitialize)numBonus).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtName;
        private Label label1;
        private TextBox txtPosition;
        private NumericUpDown numRate;
        private NumericUpDown numTotalDays;
        private NumericUpDown numWorkedDays;
        private NumericUpDown numBonus;
        private Button btnAdd;
        private Button btnSaveReport;
        private Button btnOpenLogs;
        private RichTextBox rtbReport;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}
