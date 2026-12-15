using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DeliveryStepanov
{
    public partial class LoginForm : Form
    {
        internal User User { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
        }

        private void enterButton_Click(object sender, EventArgs e)
        {
            try
            {
                string login = loginText.Text.Trim();
                if (login == "" || passText.Text == "")
                    throw new ArgumentException("Введите логин и пароль.");

                User = Db.Login(login, passText.Text);
                if (User == null)
                    throw new ArgumentException("Неверный логин или пароль.");

                DialogResult = DialogResult.OK;
            }
            catch (ArgumentException error)
            {
                errorLabel.Text = error.Message;
            }
            catch (SqlException)
            {
                errorLabel.Text = "Нет подключения к базе. Проверьте App.config.";
            }
        }
    }
}
