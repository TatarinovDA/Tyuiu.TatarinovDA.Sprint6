using System;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting; 
using System.IO; 
using Tyuiu.TatarinovDA.Sprint6.Task5.V8.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task5.V8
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

                string path = "InPutFileTask5V8.txt";

                double[] values = ds.LoadFromDataFile(path);

                dataGridViewOut.Columns.Clear();
                dataGridViewOut.Rows.Clear();

                dataGridViewOut.Columns.Add("Values", "Отрицательные числа");

                foreach (double val in values)
                {
                    dataGridViewOut.Rows.Add(val);
                }

                chart1.Series.Clear();
                chart1.Series.Add("Series1");
                chart1.Series["Series1"].ChartType = SeriesChartType.Column; 
                chart1.Series["Series1"].Color = System.Drawing.Color.CornflowerBlue;

                for (int i = 0; i < values.Length; i++)
                {
                    chart1.Series["Series1"].Points.AddXY(i + 1, values[i]);
                }

                chart1.ChartAreas[0].AxisX.Title = "Порядковый номер";
                chart1.ChartAreas[0].AxisY.Title = "Значение";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 5 выполнил студент группы [Ваша группа] Татаринов Д.А.\n" +
                "Программа считывает числа из файла, оставляет только отрицательные,\n" +
                "выводит их в таблицу и строит по ним столбчатую диаграмму.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
