using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using CinemaApp.Models;

namespace CinemaApp
{
    public partial class BookingForm : Form
    {
        private DatabaseHelper dbHelper;
        private Session currentSession;
        private User currentUser;
        private string selectedSeat = "";

        public BookingForm(Session session, User user)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            currentSession = session;
            currentUser = user;

            // ПРОВЕРКА: убедимся что SessionID передан
            if (currentSession.SessionID == 0)
            {
                MessageBox.Show("Ошибка: ID сеанса не передан!", "Критическая ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            this.btnConfirm.Click += btnConfirm_Click;
            this.btnCancel.Click += btnCancel_Click;

            DisplaySessionInfo();
            LoadAvailableSeats();
        }

        private void DisplaySessionInfo()
        {
            lblMovieTitle.Text = currentSession.MovieTitle;
            lblDateTime.Text = $"{currentSession.SessionDate.ToShortDateString()} {currentSession.SessionTime}";
            lblHall.Text = currentSession.Hall;
            lblPrice.Text = currentSession.Price.ToString("C");
        }

        private void LoadAvailableSeats()
        {
            try
            {
                // Используем SessionID из переданного объекта
                string query = "SELECT SeatNumber FROM Tickets WHERE SessionID = @sessionId";
                SqlParameter[] param = { new SqlParameter("@sessionId", currentSession.SessionID) };

                DataTable bookedSeats = dbHelper.GetDataTable(query, param);

                flpSeats.Controls.Clear();

                for (int row = 1; row <= 5; row++)
                {
                    for (char seat = 'A'; seat <= 'D'; seat++)
                    {
                        string seatNumber = $"{row}{seat}";
                        Button btnSeat = new Button
                        {
                            Text = seatNumber,
                            Width = 60,
                            Height = 60,
                            Tag = seatNumber,
                            BackColor = System.Drawing.Color.Green
                        };

                        // Проверяем, забронировано ли место
                        foreach (DataRow r in bookedSeats.Rows)
                        {
                            if (r["SeatNumber"].ToString() == seatNumber)
                            {
                                btnSeat.BackColor = System.Drawing.Color.Red;
                                btnSeat.Enabled = false;
                                break;
                            }
                        }

                        btnSeat.Click += BtnSeat_Click;
                        flpSeats.Controls.Add(btnSeat);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки мест: " + ex.Message);
            }
        }

        private void BtnSeat_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;

            // Снимаем выделение с предыдущего места
            foreach (Button b in flpSeats.Controls)
            {
                if (b.BackColor == System.Drawing.Color.Yellow)
                {
                    b.BackColor = System.Drawing.Color.Green;
                }
            }

            // Выделяем выбранное место
            btn.BackColor = System.Drawing.Color.Yellow;
            selectedSeat = btn.Tag.ToString();
            lblSelectedSeat.Text = $"Выбрано место: {selectedSeat}";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            // Проверка выбора места
            if (string.IsNullOrEmpty(selectedSeat))
            {
                MessageBox.Show("Выберите место!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Проверка заполнения полей
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) ||
                string.IsNullOrWhiteSpace(txtCustomerPhone.Text))
            {
                MessageBox.Show("Введите имя и телефон!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"INSERT INTO Tickets (SessionID, UserID, CustomerName, CustomerPhone, SeatNumber, IsPaid) 
                               VALUES (@sessionId, @userId, @name, @phone, @seat, @paid)";

                SqlParameter[] parameters = {
                    new SqlParameter("@sessionId", currentSession.SessionID),
                    new SqlParameter("@userId", currentUser?.UserID ?? (object)DBNull.Value),
                    new SqlParameter("@name", txtCustomerName.Text),
                    new SqlParameter("@phone", txtCustomerPhone.Text),
                    new SqlParameter("@seat", selectedSeat),
                    new SqlParameter("@paid", chkPayNow.Checked)
                };

                if (dbHelper.ExecuteNonQuery(query, parameters))
                {
                    MessageBox.Show("Билет успешно забронирован!", "Успешно",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при бронировании!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
