using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using OfficeOpenXml;
using System.IO;

namespace CinemaApp
{
    public partial class AdminForm : Form
    {
        private DatabaseHelper dbHelper;

        public AdminForm()
        {
            ExcelPackage.License.SetNonCommercialPersonal("CinemaApp");
            InitializeComponent();
            dbHelper = new DatabaseHelper();

            LoadMovies();
            LoadSessions();
            LoadBookings();
        }

        private void LoadMovies()
        {
            string query = "SELECT MovieID, Title, Genre, Duration FROM Movies";
            dgvMovies.DataSource = dbHelper.GetDataTable(query);
            dgvMovies.Columns["MovieID"].Visible = false;
            dgvMovies.Columns["Title"].HeaderText = "Название";
            dgvMovies.Columns["Genre"].HeaderText = "Жанр";
            dgvMovies.Columns["Duration"].HeaderText = "Длительность (мин)";
        }

        private void btnAddMovie_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMovieTitle.Text) ||
                string.IsNullOrWhiteSpace(txtMovieGenre.Text))
            {
                MessageBox.Show("Заполните название и жанр!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"INSERT INTO Movies (Title, Genre, Duration, Description) 
                             VALUES (@title, @genre, @duration, @desc)";
            SqlParameter[] parameters = {
                new SqlParameter("@title", txtMovieTitle.Text),
                new SqlParameter("@genre", txtMovieGenre.Text),
                new SqlParameter("@duration", string.IsNullOrWhiteSpace(txtMovieDuration.Text) ? 0 : int.Parse(txtMovieDuration.Text)),
                new SqlParameter("@desc", txtMovieDesc.Text)
            };

            if (dbHelper.ExecuteNonQuery(query, parameters))
            {
                MessageBox.Show("Фильм добавлен!", "Успешно",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtMovieTitle.Clear();
                txtMovieGenre.Clear();
                txtMovieDuration.Clear();
                txtMovieDesc.Clear();
                LoadMovies();
            }
        }

        private void btnDeleteMovie_Click(object sender, EventArgs e)
        {
            if (dgvMovies.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите фильм!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int movieId = Convert.ToInt32(dgvMovies.SelectedRows[0].Cells["MovieID"].Value);
            string title = dgvMovies.SelectedRows[0].Cells["Title"].Value.ToString();

            if (MessageBox.Show($"Удалить фильм \"{title}\"?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (dbHelper.ExecuteNonQuery("DELETE FROM Movies WHERE MovieID = @id",
                    new SqlParameter("@id", movieId)))
                {
                    MessageBox.Show("Фильм удалён!", "Успешно",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadMovies();
                    LoadSessions();
                }
            }
        }

        private void LoadSessions()
        {
            string query = @"SELECT s.SessionID, m.Title, s.SessionDate, s.SessionTime, s.Hall, s.Price
                            FROM Sessions s
                            JOIN Movies m ON s.MovieID = m.MovieID";
            dgvSessions.DataSource = dbHelper.GetDataTable(query);
            dgvSessions.Columns["SessionID"].Visible = false;
            dgvSessions.Columns["Title"].HeaderText = "Фильм";
            dgvSessions.Columns["SessionDate"].HeaderText = "Дата";
            dgvSessions.Columns["SessionTime"].HeaderText = "Время";
            dgvSessions.Columns["Hall"].HeaderText = "Зал";
            dgvSessions.Columns["Price"].HeaderText = "Цена";
        }

        private void btnAddSession_Click(object sender, EventArgs e)
        {
            if (cmbSessionMovie.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtSessionHall.Text) ||
                string.IsNullOrWhiteSpace(txtSessionPrice.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = @"INSERT INTO Sessions (MovieID, SessionDate, SessionTime, Hall, Price)
                             VALUES (@movieId, @date, @time, @hall, @price)";
            SqlParameter[] parameters = {
                new SqlParameter("@movieId", cmbSessionMovie.SelectedValue),
                new SqlParameter("@date", dtpSessionDate.Value.Date),
                new SqlParameter("@time", dtpSessionTime.Value.TimeOfDay),
                new SqlParameter("@hall", txtSessionHall.Text),
                new SqlParameter("@price", decimal.Parse(txtSessionPrice.Text))
            };

            if (dbHelper.ExecuteNonQuery(query, parameters))
            {
                MessageBox.Show("Сеанс добавлен!", "Успешно",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtSessionHall.Clear();
                txtSessionPrice.Clear();
                LoadSessions();
            }
        }

        private void btnDeleteSession_Click(object sender, EventArgs e)
        {
            if (dgvSessions.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите сеанс!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int sessionId = Convert.ToInt32(dgvSessions.SelectedRows[0].Cells["SessionID"].Value);

            if (MessageBox.Show("Удалить сеанс?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (dbHelper.ExecuteNonQuery("DELETE FROM Sessions WHERE SessionID = @id",
                    new SqlParameter("@id", sessionId)))
                {
                    MessageBox.Show("Сеанс удалён!", "Успешно",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadSessions();
                }
            }
        }

        private void LoadMoviesCombo()
        {
            string query = "SELECT MovieID, Title FROM Movies";
            DataTable dt = dbHelper.GetDataTable(query);
            cmbSessionMovie.DataSource = dt;
            cmbSessionMovie.DisplayMember = "Title";
            cmbSessionMovie.ValueMember = "MovieID";
        }

        private void LoadBookings()
        {
            string query = @"SELECT t.TicketID, m.Title, s.SessionDate, s.SessionTime, 
                                    t.CustomerName, t.CustomerPhone, t.SeatNumber, t.IsPaid
                            FROM Tickets t
                            JOIN Sessions s ON t.SessionID = s.SessionID
                            JOIN Movies m ON s.MovieID = m.MovieID";
            dgvBookings.DataSource = dbHelper.GetDataTable(query);
            dgvBookings.Columns["TicketID"].Visible = false;
            dgvBookings.Columns["Title"].HeaderText = "Фильм";
            dgvBookings.Columns["SessionDate"].HeaderText = "Дата";
            dgvBookings.Columns["SessionTime"].HeaderText = "Время";
            dgvBookings.Columns["CustomerName"].HeaderText = "Клиент";
            dgvBookings.Columns["CustomerPhone"].HeaderText = "Телефон";
            dgvBookings.Columns["SeatNumber"].HeaderText = "Место";
            dgvBookings.Columns["IsPaid"].HeaderText = "Оплачено";
        }

        private void btnEditBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите бронирование!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ticketId = Convert.ToInt32(dgvBookings.SelectedRows[0].Cells["TicketID"].Value);
            EditTicketForm editForm = new EditTicketForm(ticketId);
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadBookings();
            }
        }

        private void btnDeleteBooking_Click(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите бронирование!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int ticketId = Convert.ToInt32(dgvBookings.SelectedRows[0].Cells["TicketID"].Value);

            if (MessageBox.Show("Удалить бронирование?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (dbHelper.ExecuteNonQuery("DELETE FROM Tickets WHERE TicketID = @id",
                    new SqlParameter("@id", ticketId)))
                {
                    MessageBox.Show("Бронирование удалено!", "Успешно",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadBookings();
                }
            }
        }

        private void btnExportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"SELECT m.Title, s.SessionDate, s.SessionTime, s.Hall,
                                        t.CustomerName, t.CustomerPhone, t.SeatNumber, t.IsPaid
                                FROM Tickets t
                                JOIN Sessions s ON t.SessionID = s.SessionID
                                JOIN Movies m ON s.MovieID = m.MovieID";

                DataTable dt = dbHelper.GetDataTable(query);

                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "Excel Files|*.xlsx",
                    FileName = $"Бронирования_{DateTime.Now:dd-MM-yyyy}"
                };

                if (saveDialog.ShowDialog() != DialogResult.OK) return;

                using (ExcelPackage package = new ExcelPackage())
                {
                    ExcelWorksheet ws = package.Workbook.Worksheets.Add("Бронирования");

                    // Заголовки
                    ws.Cells[1, 1].Value = "Фильм";
                    ws.Cells[1, 2].Value = "Дата";
                    ws.Cells[1, 3].Value = "Время";
                    ws.Cells[1, 4].Value = "Зал";
                    ws.Cells[1, 5].Value = "Клиент";
                    ws.Cells[1, 6].Value = "Телефон";
                    ws.Cells[1, 7].Value = "Место";
                    ws.Cells[1, 8].Value = "Оплачено";

                    // Стиль заголовков
                    using (var range = ws.Cells[1, 1, 1, 8])
                    {
                        range.Style.Font.Bold = true;
                        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                        range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                    }

                    // Данные
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow row = dt.Rows[i];
                        ws.Cells[i + 2, 1].Value = row["Title"].ToString();
                        ws.Cells[i + 2, 2].Value = Convert.ToDateTime(row["SessionDate"]).ToString("dd.MM.yyyy");
                        ws.Cells[i + 2, 3].Value = row["SessionTime"].ToString();
                        ws.Cells[i + 2, 4].Value = row["Hall"].ToString();
                        ws.Cells[i + 2, 5].Value = row["CustomerName"].ToString();
                        ws.Cells[i + 2, 6].Value = row["CustomerPhone"].ToString();
                        ws.Cells[i + 2, 7].Value = row["SeatNumber"].ToString();
                        ws.Cells[i + 2, 8].Value = Convert.ToBoolean(row["IsPaid"]) ? "Да" : "Нет";
                    }

                    ws.Cells.AutoFitColumns();

                    FileInfo fi = new FileInfo(saveDialog.FileName);
                    package.SaveAs(fi);
                }

                MessageBox.Show("Файл успешно сохранён!", "Успешно",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl.SelectedTab == tabSessions)
            {
                LoadMoviesCombo();
            }
        }
    }
}