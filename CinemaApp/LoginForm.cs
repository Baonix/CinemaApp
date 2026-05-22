using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using CinemaApp.Models;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

namespace CinemaApp
{
    public partial class LoginForm : Form
    {
        private DatabaseHelper dbHelper;

        public LoginForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            this.btnLogin.Click += btnLogin_Click;
            this.btnRegister.Click += btnRegister_Click;
            this.btnGuestLogin.Click += btnGuestLogin_Click;
            this.chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // Проверка подключения к БД
            if (!dbHelper.TestConnection())
            {
                MessageBox.Show("Проблема с подключением к базе данных", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Дизайн формы (добавьте элементы через конструктор)
        // Понадобятся: txtUsername, txtPassword, btnLogin, btnRegister, chkShowPassword

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = "SELECT * FROM Users WHERE Username = @username AND Password = @password";
                SqlParameter[] parameters = {
                    new SqlParameter("@username", txtUsername.Text),
                    new SqlParameter("@password", txtPassword.Text)
                };

                DataTable dt = dbHelper.GetDataTable(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];

                    // Создаем объект пользователя
                    User currentUser = new User
                    {
                        UserID = Convert.ToInt32(row["UserID"]),
                        Username = row["Username"].ToString(),
                        Email = row["Email"].ToString(),
                        Role = row["Role"].ToString(),
                        FullName = row["FullName"].ToString()
                    };

                    MessageBox.Show($"Добро пожаловать, {currentUser.FullName}!", "Успешно", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Открываем главную форму в зависимости от роли
                    if (currentUser.Role == "Manager")
                    {
                        AdminForm adminForm = new AdminForm();
                        this.Hide();
                        adminForm.ShowDialog();
                        this.Close();
                    }
                    else
                    {
                        MainForm mainForm = new MainForm(currentUser);
                        this.Hide();
                        mainForm.ShowDialog();
                        this.Close();
                    }
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к базе данных: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.ShowDialog();
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        // Вход без регистрации (как гость)
        private void btnGuestLogin_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm(null); // null - значит гость
            this.Hide();
            mainForm.ShowDialog();
            this.Close();
        }

        private void lblUsername_Click(object sender, EventArgs e)
        {

        }
    }
}
