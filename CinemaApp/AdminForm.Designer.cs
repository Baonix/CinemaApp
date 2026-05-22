namespace CinemaApp
{
    partial class AdminForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabMovies = new System.Windows.Forms.TabPage();
            this.tabSessions = new System.Windows.Forms.TabPage();
            this.tabBookings = new System.Windows.Forms.TabPage();

            // Фильмы
            this.dgvMovies = new System.Windows.Forms.DataGridView();
            this.txtMovieTitle = new System.Windows.Forms.TextBox();
            this.txtMovieGenre = new System.Windows.Forms.TextBox();
            this.txtMovieDuration = new System.Windows.Forms.TextBox();
            this.txtMovieDesc = new System.Windows.Forms.TextBox();
            this.btnAddMovie = new System.Windows.Forms.Button();
            this.btnDeleteMovie = new System.Windows.Forms.Button();
            this.lblMovieTitle = new System.Windows.Forms.Label();
            this.lblMovieGenre = new System.Windows.Forms.Label();
            this.lblMovieDuration = new System.Windows.Forms.Label();
            this.lblMovieDesc = new System.Windows.Forms.Label();

            // Сеансы
            this.dgvSessions = new System.Windows.Forms.DataGridView();
            this.cmbSessionMovie = new System.Windows.Forms.ComboBox();
            this.dtpSessionDate = new System.Windows.Forms.DateTimePicker();
            this.dtpSessionTime = new System.Windows.Forms.DateTimePicker();
            this.txtSessionHall = new System.Windows.Forms.TextBox();
            this.txtSessionPrice = new System.Windows.Forms.TextBox();
            this.btnAddSession = new System.Windows.Forms.Button();
            this.btnDeleteSession = new System.Windows.Forms.Button();
            this.lblSessionMovie = new System.Windows.Forms.Label();
            this.lblSessionDate = new System.Windows.Forms.Label();
            this.lblSessionTime = new System.Windows.Forms.Label();
            this.lblSessionHall = new System.Windows.Forms.Label();
            this.lblSessionPrice = new System.Windows.Forms.Label();

            // Бронирования
            this.dgvBookings = new System.Windows.Forms.DataGridView();
            this.btnEditBooking = new System.Windows.Forms.Button();
            this.btnDeleteBooking = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();

            this.btnLogout = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ===== TAB CONTROL =====
            this.tabControl.Location = new System.Drawing.Point(10, 10);
            this.tabControl.Size = new System.Drawing.Size(960, 580);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndexChanged += tabControl_SelectedIndexChanged;
            this.tabControl.Controls.Add(this.tabMovies);
            this.tabControl.Controls.Add(this.tabSessions);
            this.tabControl.Controls.Add(this.tabBookings);

            // ===== TAB MOVIES =====
            this.tabMovies.Text = "Фильмы";
            this.tabMovies.Name = "tabMovies";

            this.dgvMovies.Location = new System.Drawing.Point(10, 10);
            this.dgvMovies.Size = new System.Drawing.Size(700, 480);
            this.dgvMovies.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMovies.MultiSelect = false;
            this.dgvMovies.ReadOnly = true;
            this.dgvMovies.AllowUserToAddRows = false;
            this.tabMovies.Controls.Add(this.dgvMovies);

            this.lblMovieTitle.Text = "Название:";
            this.lblMovieTitle.Location = new System.Drawing.Point(730, 20);
            this.lblMovieTitle.AutoSize = true;
            this.tabMovies.Controls.Add(this.lblMovieTitle);

            this.txtMovieTitle.Location = new System.Drawing.Point(730, 40);
            this.txtMovieTitle.Size = new System.Drawing.Size(200, 20);
            this.tabMovies.Controls.Add(this.txtMovieTitle);

            this.lblMovieGenre.Text = "Жанр:";
            this.lblMovieGenre.Location = new System.Drawing.Point(730, 75);
            this.lblMovieGenre.AutoSize = true;
            this.tabMovies.Controls.Add(this.lblMovieGenre);

            this.txtMovieGenre.Location = new System.Drawing.Point(730, 95);
            this.txtMovieGenre.Size = new System.Drawing.Size(200, 20);
            this.tabMovies.Controls.Add(this.txtMovieGenre);

            this.lblMovieDuration.Text = "Длительность (мин):";
            this.lblMovieDuration.Location = new System.Drawing.Point(730, 130);
            this.lblMovieDuration.AutoSize = true;
            this.tabMovies.Controls.Add(this.lblMovieDuration);

            this.txtMovieDuration.Location = new System.Drawing.Point(730, 150);
            this.txtMovieDuration.Size = new System.Drawing.Size(200, 20);
            this.tabMovies.Controls.Add(this.txtMovieDuration);

            this.lblMovieDesc.Text = "Описание:";
            this.lblMovieDesc.Location = new System.Drawing.Point(730, 185);
            this.lblMovieDesc.AutoSize = true;
            this.tabMovies.Controls.Add(this.lblMovieDesc);

            this.txtMovieDesc.Location = new System.Drawing.Point(730, 205);
            this.txtMovieDesc.Size = new System.Drawing.Size(200, 60);
            this.txtMovieDesc.Multiline = true;
            this.tabMovies.Controls.Add(this.txtMovieDesc);

            this.btnAddMovie.Text = "Добавить фильм";
            this.btnAddMovie.Location = new System.Drawing.Point(730, 280);
            this.btnAddMovie.Size = new System.Drawing.Size(200, 30);
            this.btnAddMovie.BackColor = System.Drawing.Color.LightGreen;
            this.btnAddMovie.Click += btnAddMovie_Click;
            this.tabMovies.Controls.Add(this.btnAddMovie);

            this.btnDeleteMovie.Text = "Удалить фильм";
            this.btnDeleteMovie.Location = new System.Drawing.Point(730, 320);
            this.btnDeleteMovie.Size = new System.Drawing.Size(200, 30);
            this.btnDeleteMovie.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteMovie.Click += btnDeleteMovie_Click;
            this.tabMovies.Controls.Add(this.btnDeleteMovie);

            // ===== TAB SESSIONS =====
            this.tabSessions.Text = "Сеансы";
            this.tabSessions.Name = "tabSessions";

            this.dgvSessions.Location = new System.Drawing.Point(10, 10);
            this.dgvSessions.Size = new System.Drawing.Size(700, 480);
            this.dgvSessions.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSessions.MultiSelect = false;
            this.dgvSessions.ReadOnly = true;
            this.dgvSessions.AllowUserToAddRows = false;
            this.tabSessions.Controls.Add(this.dgvSessions);

            this.lblSessionMovie.Text = "Фильм:";
            this.lblSessionMovie.Location = new System.Drawing.Point(730, 20);
            this.lblSessionMovie.AutoSize = true;
            this.tabSessions.Controls.Add(this.lblSessionMovie);

            this.cmbSessionMovie.Location = new System.Drawing.Point(730, 40);
            this.cmbSessionMovie.Size = new System.Drawing.Size(200, 20);
            this.cmbSessionMovie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.tabSessions.Controls.Add(this.cmbSessionMovie);

            this.lblSessionDate.Text = "Дата:";
            this.lblSessionDate.Location = new System.Drawing.Point(730, 75);
            this.lblSessionDate.AutoSize = true;
            this.tabSessions.Controls.Add(this.lblSessionDate);

            this.dtpSessionDate.Location = new System.Drawing.Point(730, 95);
            this.dtpSessionDate.Size = new System.Drawing.Size(200, 20);
            this.dtpSessionDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.tabSessions.Controls.Add(this.dtpSessionDate);

            this.lblSessionTime.Text = "Время:";
            this.lblSessionTime.Location = new System.Drawing.Point(730, 130);
            this.lblSessionTime.AutoSize = true;
            this.tabSessions.Controls.Add(this.lblSessionTime);

            this.dtpSessionTime.Location = new System.Drawing.Point(730, 150);
            this.dtpSessionTime.Size = new System.Drawing.Size(200, 20);
            this.dtpSessionTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpSessionTime.ShowUpDown = true;
            this.tabSessions.Controls.Add(this.dtpSessionTime);

            this.lblSessionHall.Text = "Зал:";
            this.lblSessionHall.Location = new System.Drawing.Point(730, 185);
            this.lblSessionHall.AutoSize = true;
            this.tabSessions.Controls.Add(this.lblSessionHall);

            this.txtSessionHall.Location = new System.Drawing.Point(730, 205);
            this.txtSessionHall.Size = new System.Drawing.Size(200, 20);
            this.tabSessions.Controls.Add(this.txtSessionHall);

            this.lblSessionPrice.Text = "Цена:";
            this.lblSessionPrice.Location = new System.Drawing.Point(730, 240);
            this.lblSessionPrice.AutoSize = true;
            this.tabSessions.Controls.Add(this.lblSessionPrice);

            this.txtSessionPrice.Location = new System.Drawing.Point(730, 260);
            this.txtSessionPrice.Size = new System.Drawing.Size(200, 20);
            this.tabSessions.Controls.Add(this.txtSessionPrice);

            this.btnAddSession.Text = "Добавить сеанс";
            this.btnAddSession.Location = new System.Drawing.Point(730, 300);
            this.btnAddSession.Size = new System.Drawing.Size(200, 30);
            this.btnAddSession.BackColor = System.Drawing.Color.LightGreen;
            this.btnAddSession.Click += btnAddSession_Click;
            this.tabSessions.Controls.Add(this.btnAddSession);

            this.btnDeleteSession.Text = "Удалить сеанс";
            this.btnDeleteSession.Location = new System.Drawing.Point(730, 340);
            this.btnDeleteSession.Size = new System.Drawing.Size(200, 30);
            this.btnDeleteSession.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteSession.Click += btnDeleteSession_Click;
            this.tabSessions.Controls.Add(this.btnDeleteSession);

            // ===== TAB BOOKINGS =====
            this.tabBookings.Text = "Бронирования";
            this.tabBookings.Name = "tabBookings";

            this.dgvBookings.Location = new System.Drawing.Point(10, 10);
            this.dgvBookings.Size = new System.Drawing.Size(930, 480);
            this.dgvBookings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBookings.MultiSelect = false;
            this.dgvBookings.ReadOnly = true;
            this.dgvBookings.AllowUserToAddRows = false;
            this.tabBookings.Controls.Add(this.dgvBookings);

            this.btnEditBooking.Text = "Редактировать";
            this.btnEditBooking.Location = new System.Drawing.Point(10, 500);
            this.btnEditBooking.Size = new System.Drawing.Size(150, 30);
            this.btnEditBooking.BackColor = System.Drawing.Color.LightBlue;
            this.btnEditBooking.Click += btnEditBooking_Click;
            this.tabBookings.Controls.Add(this.btnEditBooking);

            this.btnDeleteBooking.Text = "Удалить";
            this.btnDeleteBooking.Location = new System.Drawing.Point(170, 500);
            this.btnDeleteBooking.Size = new System.Drawing.Size(150, 30);
            this.btnDeleteBooking.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteBooking.Click += btnDeleteBooking_Click;
            this.tabBookings.Controls.Add(this.btnDeleteBooking);

            this.btnExportExcel.Text = "Выгрузить в Excel";
            this.btnExportExcel.Location = new System.Drawing.Point(330, 500);
            this.btnExportExcel.Size = new System.Drawing.Size(150, 30);
            this.btnExportExcel.BackColor = System.Drawing.Color.LightGreen;
            this.btnExportExcel.Click += btnExportExcel_Click;
            this.tabBookings.Controls.Add(this.btnExportExcel);

            // ===== LOGOUT =====
            this.btnLogout.Text = "Выйти";
            this.btnLogout.Location = new System.Drawing.Point(880, 600);
            this.btnLogout.Size = new System.Drawing.Size(100, 30);
            this.btnLogout.BackColor = System.Drawing.Color.LightCoral;
            this.btnLogout.Click += btnLogout_Click;

            // ===== FORM =====
            this.ClientSize = new System.Drawing.Size(990, 650);
            this.Controls.Add(this.tabControl);
            this.Controls.Add(this.btnLogout);
            this.Text = "Админ панель";
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;

            this.ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabMovies;
        private System.Windows.Forms.TabPage tabSessions;
        private System.Windows.Forms.TabPage tabBookings;
        private System.Windows.Forms.DataGridView dgvMovies;
        private System.Windows.Forms.DataGridView dgvSessions;
        private System.Windows.Forms.DataGridView dgvBookings;
        private System.Windows.Forms.TextBox txtMovieTitle;
        private System.Windows.Forms.TextBox txtMovieGenre;
        private System.Windows.Forms.TextBox txtMovieDuration;
        private System.Windows.Forms.TextBox txtMovieDesc;
        private System.Windows.Forms.Button btnAddMovie;
        private System.Windows.Forms.Button btnDeleteMovie;
        private System.Windows.Forms.Label lblMovieTitle;
        private System.Windows.Forms.Label lblMovieGenre;
        private System.Windows.Forms.Label lblMovieDuration;
        private System.Windows.Forms.Label lblMovieDesc;
        private System.Windows.Forms.ComboBox cmbSessionMovie;
        private System.Windows.Forms.DateTimePicker dtpSessionDate;
        private System.Windows.Forms.DateTimePicker dtpSessionTime;
        private System.Windows.Forms.TextBox txtSessionHall;
        private System.Windows.Forms.TextBox txtSessionPrice;
        private System.Windows.Forms.Button btnAddSession;
        private System.Windows.Forms.Button btnDeleteSession;
        private System.Windows.Forms.Label lblSessionMovie;
        private System.Windows.Forms.Label lblSessionDate;
        private System.Windows.Forms.Label lblSessionTime;
        private System.Windows.Forms.Label lblSessionHall;
        private System.Windows.Forms.Label lblSessionPrice;
        private System.Windows.Forms.Button btnEditBooking;
        private System.Windows.Forms.Button btnDeleteBooking;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnLogout;
    }
}