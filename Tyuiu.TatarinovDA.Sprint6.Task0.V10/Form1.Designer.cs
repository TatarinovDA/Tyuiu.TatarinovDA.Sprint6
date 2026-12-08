namespace Tyuiu.TatarinovDA.Sprint6.Task0.V10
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
            formula = new Label();
            textInput = new Label();
            groupBoxInput = new GroupBox();
            textBoxIn = new TextBox();
            labelX = new Label();
            groupBoxOutput = new GroupBox();
            textBoxOut = new TextBox();
            labelResult = new Label();
            buttonInfo = new Button();
            buttonDone = new Button();
            groupBoxUslovie.SuspendLayout();
            groupBoxInput.SuspendLayout();
            groupBoxOutput.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxUslovie
            // 
            groupBoxUslovie.Controls.Add(formula);
            groupBoxUslovie.Controls.Add(textInput);
            groupBoxUslovie.Location = new Point(12, 12);
            groupBoxUslovie.Name = "groupBoxUslovie";
            groupBoxUslovie.Size = new Size(776, 138);
            groupBoxUslovie.TabIndex = 0;
            groupBoxUslovie.TabStop = false;
            groupBoxUslovie.Text = "Условие";
            // 
            // formula
            // 
            formula.AutoSize = true;
            formula.Location = new Point(543, 23);
            formula.Name = "formula";
            formula.Size = new Size(215, 20);
            formula.TabIndex = 1;
            formula.Text = "F(x) = 2.12x³ + 1.05x² + 4.1x * 2";
            // 
            // textInput
            // 
            textInput.AutoSize = true;
            textInput.Location = new Point(6, 23);
            textInput.Name = "textInput";
            textInput.Size = new Size(257, 20);
            textInput.TabIndex = 0;
            textInput.Text = "Вычислить выражение по формуле";
            // 
            // groupBoxInput
            // 
            groupBoxInput.Controls.Add(textBoxIn);
            groupBoxInput.Controls.Add(labelX);
            groupBoxInput.Location = new Point(12, 174);
            groupBoxInput.Name = "groupBoxInput";
            groupBoxInput.Size = new Size(389, 187);
            groupBoxInput.TabIndex = 1;
            groupBoxInput.TabStop = false;
            groupBoxInput.Text = "Ввод данных";
            // 
            // textBoxIn
            // 
            textBoxIn.Location = new Point(6, 46);
            textBoxIn.Name = "textBoxIn";
            textBoxIn.Size = new Size(125, 27);
            textBoxIn.TabIndex = 1;
            textBoxIn.TextChanged += textBoxIn_TextChanged;
            // 
            // labelX
            // 
            labelX.AutoSize = true;
            labelX.Location = new Point(6, 23);
            labelX.Name = "labelX";
            labelX.Size = new Size(114, 20);
            labelX.TabIndex = 0;
            labelX.Text = "Переменная Х:";
            // 
            // groupBoxOutput
            // 
            groupBoxOutput.Controls.Add(textBoxOut);
            groupBoxOutput.Controls.Add(labelResult);
            groupBoxOutput.Location = new Point(430, 174);
            groupBoxOutput.Name = "groupBoxOutput";
            groupBoxOutput.Size = new Size(358, 187);
            groupBoxOutput.TabIndex = 2;
            groupBoxOutput.TabStop = false;
            groupBoxOutput.Text = "Вывод данных";
            // 
            // textBoxOut
            // 
            textBoxOut.Location = new Point(6, 46);
            textBoxOut.Name = "textBoxOut";
            textBoxOut.ReadOnly = true;
            textBoxOut.Size = new Size(125, 27);
            textBoxOut.TabIndex = 1;
            textBoxOut.TabStop = false;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(6, 23);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(78, 20);
            labelResult.TabIndex = 0;
            labelResult.Text = "Результат:";
            // 
            // buttonInfo
            // 
            buttonInfo.Location = new Point(582, 392);
            buttonInfo.Name = "buttonInfo";
            buttonInfo.Size = new Size(51, 46);
            buttonInfo.TabIndex = 3;
            buttonInfo.Text = "?";
            buttonInfo.UseVisualStyleBackColor = true;
            buttonInfo.Click += buttonInfo_Click;
            // 
            // buttonDone
            // 
            buttonDone.Location = new Point(639, 392);
            buttonDone.Name = "buttonDone";
            buttonDone.Size = new Size(149, 46);
            buttonDone.TabIndex = 4;
            buttonDone.Text = "Выполнить";
            buttonDone.UseVisualStyleBackColor = true;
            buttonDone.Click += buttonDone_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonDone);
            Controls.Add(buttonInfo);
            Controls.Add(groupBoxOutput);
            Controls.Add(groupBoxInput);
            Controls.Add(groupBoxUslovie);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 10 | Татаринов Д.А.";
            groupBoxUslovie.ResumeLayout(false);
            groupBoxUslovie.PerformLayout();
            groupBoxInput.ResumeLayout(false);
            groupBoxInput.PerformLayout();
            groupBoxOutput.ResumeLayout(false);
            groupBoxOutput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUslovie;
        private Label formula;
        private Label textInput;
        private GroupBox groupBoxInput;
        private GroupBox groupBoxOutput;
        private Label labelX;
        private TextBox textBoxIn;
        private Label labelResult;
        private TextBox textBoxOut;
        private Button buttonInfo;
        private Button buttonDone;
    }
}
