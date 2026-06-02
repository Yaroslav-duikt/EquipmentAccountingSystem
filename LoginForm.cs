using System;
using System.Drawing;
using System.Windows.Forms;
using EquipmentAccountingSystem.Data;
using EquipmentAccountingSystem.Models;

namespace EquipmentAccountingSystem
{
    public partial class LoginForm : Form
    {
        private EquipmentStore store;

        public LoginForm()
        {
            InitializeComponent();
            
            // Ініціалізуємо сховище при старті програми
            store = new EquipmentStore();
            
            // Додаємо обробник події для кнопки "Увійти"
            button1.Click += Button1_Click;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            string login = loginField.Text;
            string pass = passField.Text;

            // Перевіряємо логін і пароль у нашому сховищі
            User user = store.CheckUser(login, pass);

            if (user != null)
            {
                // Якщо користувача знайдено, відкриваємо головну форму
                MainForm mainForm = new MainForm(store, user);
                mainForm.Show();
                this.Hide(); // Ховаємо вікно авторизації
            }
            else
            {
                // Якщо логін або пароль неправильні
                MessageBox.Show("Невірний логін або пароль!");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
            this.Close(); // Закрити програму
        }

        private void label2_MouseEnter(object sender, EventArgs e)
        {
            label2.ForeColor = Color.Red;
        }

        private void label2_MouseLeave(object sender, EventArgs e)
        {
            label2.ForeColor = Color.White;
        }

        Point lastPoint;
        private void panel1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                this.Left += e.X - lastPoint.X;
                this.Top += e.Y - lastPoint.Y;
            }
        }

        private void panel1_MouseDown(object sender, MouseEventArgs e)
        {
            lastPoint = new Point(e.X, e.Y);
        }
    }
}