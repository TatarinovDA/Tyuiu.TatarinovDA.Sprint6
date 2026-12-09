using System.Windows.Forms;
using Tyuiu.TatarinovDA.Sprint6.Task2.V3.Lib;
namespace Tyuiu.TatarinovDA.Sprint6.Task2.V3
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
                double[] values = ds.GetMassFunction(-5, 5);

                // Настраиваем колонки DataGridView программно (если не сделали это в конструкторе)
            dataGridViewResult.Columns.Clear();
            dataGridViewResult.Columns.Add("x", "x");
            dataGridViewResult.Columns.Add("fx", "F(x)");
            dataGridViewResult.Rows.Clear();

            int currentX = -5;
            foreach (double val in values)
            {
                // Добавляем новую строку с двумя значениями
                dataGridViewResult.Rows.Add(currentX, val);
                currentX++;
            }
        }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message, "Ошибка");
            }
}
        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 3 выполнил студент группы ИСТНб-26-1 Татаринов Д.А.",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
