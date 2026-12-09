namespace Tyuiu.TatarinovDA.Sprint6.Task2.V3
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
            groupBoxUslovie = new GroupBox();
            groupBoxOut = new GroupBox();
            dataGridViewResult = new DataGridView();
            buttonDone = new Button();
            buttonInfo = new Button();
            label1 = new Label();
            label2 = new Label();
            groupBoxUslovie.SuspendLayout();
            groupBoxOut.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).BeginInit();
            SuspendLayout();
            // 
            // groupBoxUslovie
            // 
            groupBoxUslovie.Controls.Add(label2);
            groupBoxUslovie.Controls.Add(label1);
            groupBoxUslovie.Location = new Point(12, 12);
            groupBoxUslovie.Name = "groupBoxUslovie";
            groupBoxUslovie.Size = new Size(776, 168);
            groupBoxUslovie.TabIndex = 0;
            groupBoxUslovie.TabStop = false;
            groupBoxUslovie.Text = "Условие";
            // 
            // groupBoxOut
            // 
            groupBoxOut.Controls.Add(dataGridViewResult);
            groupBoxOut.Location = new Point(12, 186);
            groupBoxOut.Name = "groupBoxOut";
            groupBoxOut.Size = new Size(776, 198);
            groupBoxOut.TabIndex = 1;
            groupBoxOut.TabStop = false;
            groupBoxOut.Text = "Вывод данных";
            // 
            // dataGridViewResult
            // 
            dataGridViewResult.AllowUserToAddRows = false;
            dataGridViewResult.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult.Location = new Point(6, 26);
            dataGridViewResult.Name = "dataGridViewResult";
            dataGridViewResult.ReadOnly = true;
            dataGridViewResult.RowHeadersWidth = 51;
            dataGridViewResult.Size = new Size(454, 152);
            dataGridViewResult.TabIndex = 0;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(624, 390);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(164, 48);
            buttonDone.TabIndex = 2;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonInfo
            // 
            buttonInfo.Location = new Point(566, 390);
            buttonInfo.Name = "buttonInfo";
            buttonInfo.Size = new Size(52, 48);
            buttonInfo.TabIndex = 3;
            buttonInfo.Text = "?";
            buttonInfo.UseVisualStyleBackColor = true;
            buttonInfo.Click += buttonInfo_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 23);
            label1.Name = "label1";
            label1.Size = new Size(221, 120);
            label1.TabIndex = 0;
            label1.Text = "Написать программу, \r\nкоторая выводит таблицу \r\nзначений функции:\r\nна заданном диапазоне [-5; 5]\r\nс шагом 1\r\n\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(522, 23);
            label2.Name = "label2";
            label2.Size = new Size(248, 20);
            label2.TabIndex = 1;
            label2.Text = "F(x) = sin(x)/(x+1.2) + cos(x) * 7x – 2";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonInfo);
            Controls.Add(buttonDone);
            Controls.Add(groupBoxOut);
            Controls.Add(groupBoxUslovie);
            Name = "Form1";
            Text = "Form1";
            groupBoxUslovie.ResumeLayout(false);
            groupBoxUslovie.PerformLayout();
            groupBoxOut.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUslovie;
        private GroupBox groupBoxOut;
        private DataGridView dataGridViewResult;
        private Button buttonDone;
        private Button buttonInfo;
        private Label label1;
        private Label label2;
    }
}
