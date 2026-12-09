namespace Tyuiu.TatarinovDA.Sprint6.Task1.V1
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
            labelFormula = new Label();
            labelFunction = new Label();
            groupBoxOut = new GroupBox();
            textBoxOut = new TextBox();
            buttonDone = new Button();
            buttonInfo = new Button();
            groupBoxUslovie.SuspendLayout();
            groupBoxOut.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxUslovie
            // 
            groupBoxUslovie.Controls.Add(labelFormula);
            groupBoxUslovie.Controls.Add(labelFunction);
            groupBoxUslovie.Location = new Point(12, 12);
            groupBoxUslovie.Name = "groupBoxUslovie";
            groupBoxUslovie.Size = new Size(776, 106);
            groupBoxUslovie.TabIndex = 0;
            groupBoxUslovie.TabStop = false;
            groupBoxUslovie.Text = "Условие";
            // 
            // labelFormula
            // 
            labelFormula.AutoSize = true;
            labelFormula.Location = new Point(534, 23);
            labelFormula.Name = "labelFormula";
            labelFormula.Size = new Size(236, 20);
            labelFormula.TabIndex = 1;
            labelFormula.Text = "F(x) = cos(2x) + sin(x)/(x+2.5) + 2x";
            // 
            // labelFunction
            // 
            labelFunction.AutoSize = true;
            labelFunction.Location = new Point(6, 23);
            labelFunction.Name = "labelFunction";
            labelFunction.Size = new Size(327, 60);
            labelFunction.TabIndex = 0;
            labelFunction.Text = "Написать программу, \r\nкоторая выводит таблицу значений функции \r\nв диапазоне от -5 до 5";
            // 
            // groupBoxOut
            // 
            groupBoxOut.Controls.Add(textBoxOut);
            groupBoxOut.Location = new Point(12, 118);
            groupBoxOut.Name = "groupBoxOut";
            groupBoxOut.Size = new Size(776, 219);
            groupBoxOut.TabIndex = 1;
            groupBoxOut.TabStop = false;
            groupBoxOut.Text = "Вывод данных";
            // 
            // textBoxOut
            // 
            textBoxOut.Location = new Point(6, 26);
            textBoxOut.Multiline = true;
            textBoxOut.Name = "textBoxOut";
            textBoxOut.ReadOnly = true;
            textBoxOut.ScrollBars = ScrollBars.Vertical;
            textBoxOut.Size = new Size(125, 172);
            textBoxOut.TabIndex = 0;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(636, 383);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(152, 55);
            buttonDone.TabIndex = 2;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // buttonInfo
            // 
            buttonInfo.Location = new Point(571, 383);
            buttonInfo.Name = "buttonInfo";
            buttonInfo.Size = new Size(59, 55);
            buttonInfo.TabIndex = 3;
            buttonInfo.Text = "?";
            buttonInfo.UseVisualStyleBackColor = true;
            buttonInfo.Click += buttonInfo_Click;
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
            groupBoxOut.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUslovie;
        private Label labelFunction;
        private Label labelFormula;
        private GroupBox groupBoxOut;
        private TextBox textBoxOut;
        private Button buttonDone;
        private Button buttonInfo;
    }
}
