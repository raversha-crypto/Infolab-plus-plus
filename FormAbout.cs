using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics; // ОБЯЗАТЕЛЬНО для работы ссылки на YouTube

namespace Infolab
{
    public partial class FormAbout : Form
    {
        public FormAbout()
        {
            InitializeComponent();
        }

        // 1. КНОПКА "ОК" (Закрывает окно)
        private void btnOk_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // 2. КНОПКА "YOUTUBE" (Переход на канал)
        private void btnYouTube_Click(object sender, EventArgs e)
        {
            string url = "https://www.youtube.com/@hawaii_official/videos"; // Твоя ссылка
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = url,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error when opening link: " + ex.Message);
            }
        }

        // 3. ПАСХАЛКА (Клик по логотипу)
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Меняем текст и цвет заголовка (убедись, что имя label1 верное)
            label1.Text = "There is no such thing as too much RAM!";
            label1.ForeColor = Color.Red;

            // "Прыжок" иконки
            pictureBox1.Width += 10;
            pictureBox1.Height += 10;

            MessageBox.Show("Creating a folder named \"con\" still doesn't work...", "Easter egg found!");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void FormAbout_Load(object sender, EventArgs e)
        {

        }
    }
}
