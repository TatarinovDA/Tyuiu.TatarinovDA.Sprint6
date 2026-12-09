using System;
using System.Windows.Forms;
using Tyuiu.TatarinovDA.Sprint6.Task0.V10.Lib;
namespace Tyuiu.TatarinovDA.Sprint6.Task0.V10
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBoxIn_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();

                double x = Convert.ToDouble(textBoxIn.Text);

                double result = ds.Calculate((int)x);

                textBoxOut.Text = result.ToString();
            }
            catch
            {
                MessageBox.Show("Проверьте правильность ввода числа.", "Ошибка");
            }
        }

        private void buttonInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "Таск 0 выполнил студент группы ИСТНб-26-1 Татаринов Д.А.",
        "Сообщение",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }
    }
}
