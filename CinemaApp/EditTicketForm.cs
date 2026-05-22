using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace CinemaApp
{
    public partial class EditTicketForm : Form
    {
        private DatabaseHelper dbHelper;
        private int ticketId;
        private DataRow ticketData;

        public EditTicketForm(int id)
        {
            InitializeComponent();
            dbHelper = new DatabaseHelper();
            ticketId = id;
            this.btnSave.Click += btnSave_Click;
            this.btnCancel.Click += btnCancel_Click;
            LoadTicketData();
        }

        private void LoadTicketData()
        {
            try
            {
                string query = @"SELECT t.*, m.Title, s.SessionDate, s.SessionTime 
                               FROM Tickets t
                               JOIN Sessions s ON t.SessionID = s.SessionID
                               JOIN Movies m ON s.MovieID = m.MovieID
                               WHERE t.TicketID = @id";

                SqlParameter[] param = { new SqlParameter("@id", ticketId) };
                DataTable dt = dbHelper.GetDataTable(query, param);

                if (dt.Rows.Count > 0)
                {
                    ticketData = dt.Rows[0];

                    // Заполняем поля
                    txtMovieTitle.Text = ticketData["Title"].ToString();
                    txtCustomerName.Text = ticketData["CustomerName"].ToString();
                    txtCustomerPhone.Text = ticketData["CustomerPhone"].ToString();
                    txtSeatNumber.Text = ticketData["SeatNumber"].ToString();
                    chkIsPaid.Checked = Convert.ToBoolean(ticketData["IsPaid"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки данных: " + ex.Message);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string query = @"UPDATE Tickets 
                               SET CustomerName = @name, CustomerPhone = @phone, 
                                   SeatNumber = @seat, IsPaid = @paid 
                               WHERE TicketID = @id";

                SqlParameter[] parameters = {
                    new SqlParameter("@name", txtCustomerName.Text),
                    new SqlParameter("@phone", txtCustomerPhone.Text),
                    new SqlParameter("@seat", txtSeatNumber.Text),
                    new SqlParameter("@paid", chkIsPaid.Checked),
                    new SqlParameter("@id", ticketId)
                };

                if (dbHelper.ExecuteNonQuery(query, parameters))
                {
                    MessageBox.Show("Данные обновлены!", "Успешно",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при обновлении!", "Ошибка",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
