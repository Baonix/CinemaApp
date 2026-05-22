using System;
using System.Data;
using System.Windows.Forms;
using CinemaApp.Models;

namespace CinemaApp
{
    public partial class MainForm : Form
    {
        private DatabaseHelper dbHelper;
        private User currentUser;

        public MainForm(User user)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            currentUser = user;

            //this.dgvSessions.CellClick += dgvSessions_CellClick;

            // Показываем приветствие
            if (currentUser != null)
                lblWelcome.Text = $"Добро пожаловать, {currentUser.FullName}";
            else
                lblWelcome.Text = "Добро пожаловать, Гость";

            // Загружаем данные
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Добавляем s.SessionID в SELECT
                string query = @"SELECT s.SessionID, m.Title, s.SessionDate, s.SessionTime, s.Hall, s.Price 
                       FROM Movies m 
                       JOIN Sessions s ON m.MovieID = s.MovieID";

                DataTable dt = dbHelper.GetDataTable(query);
                dgvSessions.DataSource = dt;

                if (dt.Rows.Count > 0)
                {
                    // Скрываем колонку SessionID (она нужна только для передачи ID)
                    dgvSessions.Columns["SessionID"].Visible = false;

                    dgvSessions.Columns["Title"].HeaderText = "Movie";
                    dgvSessions.Columns["SessionDate"].HeaderText = "Date";
                    dgvSessions.Columns["SessionTime"].HeaderText = "Time";
                    dgvSessions.Columns["Hall"].HeaderText = "Hall";
                    dgvSessions.Columns["Price"].HeaderText = "Price";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }


        // Минимальные обработчики
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnBookTicket_Click(object sender, EventArgs e)
        {
            if (dgvSessions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a session!", "Info");
                return;
            }

            try
            {
                DataGridViewRow selectedRow = dgvSessions.SelectedRows[0];

                Session selectedSession = new Session();

                // Обязательно передаем SessionID!
                selectedSession.SessionID = Convert.ToInt32(selectedRow.Cells["SessionID"].Value);
                selectedSession.MovieTitle = selectedRow.Cells["Title"].Value.ToString();
                selectedSession.SessionDate = Convert.ToDateTime(selectedRow.Cells["SessionDate"].Value);
                selectedSession.SessionTime = TimeSpan.Parse(selectedRow.Cells["SessionTime"].Value.ToString());
                selectedSession.Hall = selectedRow.Cells["Hall"].Value.ToString();
                selectedSession.Price = Convert.ToDecimal(selectedRow.Cells["Price"].Value);

                BookingForm bookingForm = new BookingForm(selectedSession, currentUser);
                bookingForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }
    }
}