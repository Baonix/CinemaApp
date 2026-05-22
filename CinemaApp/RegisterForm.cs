using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CinemaApp
{
    public partial class RegisterForm : Form
    {
        private DatabaseHelper dbHelper;

        public RegisterForm()
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            this.btnRegister.Click += btnRegister_Click;
            this.btnCancel.Click += btnCancel_Click;
        }

        // Элементы: txtUsername, txtPassword, txtConfirmPassword, txtEmail, txtFullName, btnRegister, btnCancel

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Заполните все обязательные поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка совпадения паролей
            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка длины пароля
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Проверяем, существует ли уже такой пользователь
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                SqlParameter[] checkParams = { new SqlParameter("@username", txtUsername.Text) };
                DataTable dt = dbHelper.GetDataTable(checkQuery, checkParams);

                if (Convert.ToInt32(dt.Rows[0][0]) > 0)
                {
                    MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Регистрируем нового пользователя
                string insertQuery = @"INSERT INTO Users (Username, Password, Email, Role, FullName) 
                                      VALUES (@username, @password, @email, 'User', @fullName)";

                SqlParameter[] parameters = {
                    new SqlParameter("@username", txtUsername.Text),
                    new SqlParameter("@password", txtPassword.Text),
                    new SqlParameter("@email", txtEmail.Text),
                    new SqlParameter("@fullName", txtFullName.Text)
                };

                if (dbHelper.ExecuteNonQuery(insertQuery, parameters))
                {
                    MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успешно",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при регистрации. Попробуйте позже.", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }
    }
}