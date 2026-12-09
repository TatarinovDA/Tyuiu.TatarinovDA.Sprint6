using System;
using System.IO; 
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; 
using Tyuiu.TatarinovDA.Sprint6.Task4.V27.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task4.V27
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                int start = -5, stop = 5;

                double[] values = ds.GetMassFunction(start, stop);

                string resultTable = "x\t\tF(x)\r\n";
                resultTable += "--------------------\r\n";

                chart1.Series.Clear();
                chart1.Series.Add("F(x)");
                chart1.Series["F(x)"].ChartType = SeriesChartType.Line; 
                chart1.Series["F(x)"].BorderWidth = 2; 
                chart1.Series["F(x)"].Color = System.Drawing.Color.Blue;

                int currentX = start;
                foreach (double val in values)
                {
                    resultTable += $"{currentX}\t\t{val}\r\n";

                    chart1.Series["F(x)"].Points.AddXY(currentX, val);

                    currentX++;
                }

                textBoxOut.Text = resultTable;

                chart1.ChartAreas[0].AxisX.Title = "Ось X";
                chart1.ChartAreas[0].AxisY.Title = "Ось Y";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            try
            {
                string path = "OutPutFileTask4V27.txt";

                File.WriteAllText(path, textBoxOut.Text);

                MessageBox.Show($"Файл успешно сохранен!\nПуть: {Path.GetFullPath(path)}", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка");
            }
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 4 выполнил студент группы [Ваша группа] Татаринов Д.А.\n" +
                "Вывод таблицы значений функции, построение графика и сохранение в файл.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
