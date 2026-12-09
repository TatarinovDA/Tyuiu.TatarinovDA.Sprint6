using System;
using System.IO;
using System.Windows.Forms;
using Tyuiu.TatarinovDA.Sprint6.Task6.V20.Lib;

namespace Tyuiu.TatarinovDA.Sprint6.Task6.V20
{
    public partial class Form1 : Form
    {
        private string selectedFilePath = "";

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
                    textBoxIn.Text = File.ReadAllText(selectedFilePath);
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

                string result = ds.CollectTextFromFile(selectedFilePath);

                textBoxOut.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }
        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 6 выполнил студент группы [Ваша группа] Татаринов Д.А.\n" +
                "Программа считывает файл, находит второе слово в каждой строке\n" +
                "и объединяет их в единую строку.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
