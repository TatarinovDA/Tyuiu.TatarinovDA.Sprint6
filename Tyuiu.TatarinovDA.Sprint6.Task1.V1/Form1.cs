using System;
using System.Windows.Forms;
using Tyuiu.TatarinovDA.Sprint6.Task1.V1.Lib;
namespace Tyuiu.TatarinovDA.Sprint6.Task1.V1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void buttonDone_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();

            int startValue = -5;
            int stopValue = 5;

            double[] values = ds.GetMassFunction(startValue, stopValue);

            string resultTable = "x\t\tF(x)\r\n";
            resultTable += "------------------------\r\n";

            int currentX = startValue;
            foreach (double val in values)
            {
                resultTable += $"{currentX}\t\t{val}\r\n";
                currentX++;
            }

            textBoxOut.Text = resultTable;
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 1 выполнил студент группы ИСТНб-26-1 Татаринов Д.А.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        } 
    }
}
