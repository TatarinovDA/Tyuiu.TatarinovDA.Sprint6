using System;
using System.Windows.Forms;
using Tyuiu.TatarinovDA.Sprint6.Task3.V30.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task3.V30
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

                int[,] matrix = {
                    { -9, -4, 17, -1, -20 },
                    { -19, 18, -4, 2, 14 },
                    { -12, 16, -2, 7, 18 },
                    { -16, 15, 4, -12, -13 },
                    { -15, -4, -16, 1, -14 }
                };

                int[,] resultMatrix = ds.Calculate(matrix);

                int rows = resultMatrix.GetLength(0);
                int cols = resultMatrix.GetLength(1);

                dataGridViewMatrix.ColumnCount = cols;
                dataGridViewMatrix.RowCount = rows;

                dataGridViewMatrix.RowHeadersVisible = false;

                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        dataGridViewMatrix.Rows[i].Cells[j].Value = resultMatrix[i, j];
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 3 выполнил студент группы ИСТНб-26-1 Татаринов Д.А.\nДан массив 5 на 5. Заменить четные значения в пятой строке на 0.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
