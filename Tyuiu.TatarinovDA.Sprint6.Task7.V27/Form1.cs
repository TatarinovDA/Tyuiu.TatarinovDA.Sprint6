using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.TatarinovDA.Sprint6.Task7.V27.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task7.V27
{
    public partial class Form1 : Form
    {
        private string selectedFilePath = "";
        private int[,] currentResultMatrix; 

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = openFileDialog1.FileName;
                try
                {
                    string[] lines = File.ReadAllLines(selectedFilePath);
                    int rows = lines.Length;
                    string[] firstLine = lines[0].Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                    int cols = firstLine.Length;

                    int[,] matrix = new int[rows, cols];
                    for (int i = 0; i < rows; i++)
                    {
                        string[] parts = lines[i].Split(new char[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                        for (int j = 0; j < cols; j++)
                        {
                            matrix[i, j] = Convert.ToInt32(parts[j].Trim());
                        }
                    }

                    LoadMatrixToGrid(dataGridViewIn, matrix);
                    dataGridViewOut.Rows.Clear(); 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при чтении файла: " + ex.Message, "Ошибка");
                }
            }
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedFilePath))
            {
                MessageBox.Show("Сначала загрузите файл!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DataService ds = new DataService();
                currentResultMatrix = ds.GetMatrix(selectedFilePath); 

                LoadMatrixToGrid(dataGridViewOut, currentResultMatrix);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обработке: " + ex.Message, "Ошибка");
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (currentResultMatrix == null)
            {
                MessageBox.Show("Сначала выполните обработку матрицы!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string savePath = saveFileDialog1.FileName;
                    int rows = currentResultMatrix.GetLength(0);
                    int cols = currentResultMatrix.GetLength(1);

                    using (StreamWriter sw = new StreamWriter(savePath))
                    {
                        for (int i = 0; i < rows; i++)
                        {
                            string[] rowValues = new string[cols];
                            for (int j = 0; j < cols; j++)
                            {
                                rowValues[j] = currentResultMatrix[i, j].ToString();
                            }
                            sw.WriteLine(string.Join(";", rowValues));
                        }
                    }
                    MessageBox.Show("Файл успешно сохранен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка");
                }
            }
        }

        private void LoadMatrixToGrid(DataGridView dgv, int[,] matrix)
        {
            dgv.Columns.Clear();
            dgv.Rows.Clear();

            int rows = matrix.GetLength(0);
            int cols = matrix.GetLength(1);

            for (int j = 0; j < cols; j++)
            {
                dgv.Columns.Add("col" + j, "Col " + (j + 1));
                dgv.Columns[j].Width = 50; 
            }

            for (int i = 0; i < rows; i++)
            {
                object[] rowData = new object[cols];
                for (int j = 0; j < cols; j++)
                {
                    rowData[j] = matrix[i, j];
                }
                dgv.Rows.Add(rowData);
            }
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 7 выполнил студент группы ИСТНб-26-1 Татаринов Д.А.\n" +
                "Программа считывает матрицу из CSV, заменяет отрицательные\n" +
                "числа в 5-й строке на -1 и сохраняет результат.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
