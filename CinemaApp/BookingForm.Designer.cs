namespace CinemaApp
{
    partial class BookingForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblMovieTitleLabel = new System.Windows.Forms.Label();
            this.lblMovieTitle = new System.Windows.Forms.Label();
            this.lblDateTimeLabel = new System.Windows.Forms.Label();
            this.lblDateTime = new System.Windows.Forms.Label();
            this.lblHallLabel = new System.Windows.Forms.Label();
            this.lblHall = new System.Windows.Forms.Label();
            this.lblPriceLabel = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblSeatsTitle = new System.Windows.Forms.Label();
            this.flpSeats = new System.Windows.Forms.FlowLayoutPanel();
            this.lblSelectedSeat = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.chkPayNow = new System.Windows.Forms.CheckBox();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Location = new System.Drawing.Point(180, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(242, 29);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "БРОНИРОВАНИЕ БИЛЕТА";

            // lblMovieTitleLabel
            this.lblMovieTitleLabel.AutoSize = true;
            this.lblMovieTitleLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblMovieTitleLabel.Location = new System.Drawing.Point(30, 50);
            this.lblMovieTitleLabel.Name = "lblMovieTitleLabel";
            this.lblMovieTitleLabel.Size = new System.Drawing.Size(52, 17);
            this.lblMovieTitleLabel.TabIndex = 1;
            this.lblMovieTitleLabel.Text = "Фильм:";

            // lblMovieTitle
            this.lblMovieTitle.AutoSize = true;
            this.lblMovieTitle.Location = new System.Drawing.Point(120, 50);
            this.lblMovieTitle.Name = "lblMovieTitle";
            this.lblMovieTitle.Size = new System.Drawing.Size(100, 16);
            this.lblMovieTitle.TabIndex = 2;
            this.lblMovieTitle.Text = "Название фильма";

            // lblDateTimeLabel
            this.lblDateTimeLabel.AutoSize = true;
            this.lblDateTimeLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblDateTimeLabel.Location = new System.Drawing.Point(30, 80);
            this.lblDateTimeLabel.Name = "lblDateTimeLabel";
            this.lblDateTimeLabel.Size = new System.Drawing.Size(98, 17);
            this.lblDateTimeLabel.TabIndex = 3;
            this.lblDateTimeLabel.Text = "Дата и время:";

            // lblDateTime
            this.lblDateTime.AutoSize = true;
            this.lblDateTime.Location = new System.Drawing.Point(140, 80);
            this.lblDateTime.Name = "lblDateTime";
            this.lblDateTime.Size = new System.Drawing.Size(80, 16);
            this.lblDateTime.TabIndex = 4;
            this.lblDateTime.Text = "00.00.0000 00:00";

            // lblHallLabel
            this.lblHallLabel.AutoSize = true;
            this.lblHallLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblHallLabel.Location = new System.Drawing.Point(30, 110);
            this.lblHallLabel.Name = "lblHallLabel";
            this.lblHallLabel.Size = new System.Drawing.Size(40, 17);
            this.lblHallLabel.TabIndex = 5;
            this.lblHallLabel.Text = "Зал:";

            // lblHall
            this.lblHall.AutoSize = true;
            this.lblHall.Location = new System.Drawing.Point(120, 110);
            this.lblHall.Name = "lblHall";
            this.lblHall.Size = new System.Drawing.Size(40, 16);
            this.lblHall.TabIndex = 6;
            this.lblHall.Text = "Зал 1";

            // lblPriceLabel
            this.lblPriceLabel.AutoSize = true;
            this.lblPriceLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblPriceLabel.Location = new System.Drawing.Point(30, 140);
            this.lblPriceLabel.Name = "lblPriceLabel";
            this.lblPriceLabel.Size = new System.Drawing.Size(46, 17);
            this.lblPriceLabel.TabIndex = 7;
            this.lblPriceLabel.Text = "Цена:";

            // lblPrice
            this.lblPrice.AutoSize = true;
            this.lblPrice.ForeColor = System.Drawing.Color.Green;
            this.lblPrice.Location = new System.Drawing.Point(120, 140);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(53, 16);
            this.lblPrice.TabIndex = 8;
            this.lblPrice.Text = "350 руб";

            // lblSeatsTitle
            this.lblSeatsTitle.AutoSize = true;
            this.lblSeatsTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblSeatsTitle.Location = new System.Drawing.Point(30, 170);
            this.lblSeatsTitle.Name = "lblSeatsTitle";
            this.lblSeatsTitle.Size = new System.Drawing.Size(193, 17);
            this.lblSeatsTitle.TabIndex = 9;
            this.lblSeatsTitle.Text = "ВЫБОР МЕСТА (зеленые - свободны)";

            // flpSeats
            this.flpSeats.BackColor = System.Drawing.Color.LightGray;
            this.flpSeats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flpSeats.Location = new System.Drawing.Point(30, 195);
            this.flpSeats.Name = "flpSeats";
            this.flpSeats.Size = new System.Drawing.Size(500, 150);
            this.flpSeats.TabIndex = 10;

            // lblSelectedSeat
            this.lblSelectedSeat.AutoSize = true;
            this.lblSelectedSeat.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.lblSelectedSeat.Location = new System.Drawing.Point(30, 355);
            this.lblSelectedSeat.Name = "lblSelectedSeat";
            this.lblSelectedSeat.Size = new System.Drawing.Size(135, 17);
            this.lblSelectedSeat.TabIndex = 11;
            this.lblSelectedSeat.Text = "Выбрано место: ";

            // lblName
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(30, 390);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(72, 16);
            this.lblName.TabIndex = 12;
            this.lblName.Text = "Ваше имя*:";

            // txtCustomerName
            this.txtCustomerName.Location = new System.Drawing.Point(120, 387);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(250, 22);
            this.txtCustomerName.TabIndex = 13;

            // lblPhone
            this.lblPhone.AutoSize = true;
            this.lblPhone.Location = new System.Drawing.Point(30, 425);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(65, 16);
            this.lblPhone.TabIndex = 14;
            this.lblPhone.Text = "Телефон*:";

            // txtCustomerPhone
            this.txtCustomerPhone.Location = new System.Drawing.Point(120, 422);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.Size = new System.Drawing.Size(250, 22);
            this.txtCustomerPhone.TabIndex = 15;

            // chkPayNow
            this.chkPayNow.AutoSize = true;
            this.chkPayNow.Location = new System.Drawing.Point(120, 455);
            this.chkPayNow.Name = "chkPayNow";
            this.chkPayNow.Size = new System.Drawing.Size(118, 20);
            this.chkPayNow.TabIndex = 16;
            this.chkPayNow.Text = "Оплатить сейчас";
            this.chkPayNow.UseVisualStyleBackColor = true;

            // btnConfirm
            this.btnConfirm.BackColor = System.Drawing.Color.LightGreen;
            this.btnConfirm.Location = new System.Drawing.Point(250, 490);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(120, 30);
            this.btnConfirm.TabIndex = 17;
            this.btnConfirm.Text = "Забронировать";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click); // ← ЭТО ВАЖНО!

            // btnCancel
            this.btnCancel.BackColor = System.Drawing.Color.LightPink;
            this.btnCancel.Location = new System.Drawing.Point(380, 490);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 18;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click); // ← ЭТО ВАЖНО!

            // BookingForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(582, 550);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.chkPayNow);
            this.Controls.Add(this.txtCustomerPhone);
            this.Controls.Add(this.lblPhone);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblSelectedSeat);
            this.Controls.Add(this.flpSeats);
            this.Controls.Add(this.lblSeatsTitle);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblPriceLabel);
            this.Controls.Add(this.lblHall);
            this.Controls.Add(this.lblHallLabel);
            this.Controls.Add(this.lblDateTime);
            this.Controls.Add(this.lblDateTimeLabel);
            this.Controls.Add(this.lblMovieTitle);
            this.Controls.Add(this.lblMovieTitleLabel);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "BookingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Бронирование билета";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    


#endregion

private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMovieTitleLabel;
        private System.Windows.Forms.Label lblMovieTitle;
        private System.Windows.Forms.Label lblDateTimeLabel;
        private System.Windows.Forms.Label lblDateTime;
        private System.Windows.Forms.Label lblHallLabel;
        private System.Windows.Forms.Label lblHall;
        private System.Windows.Forms.Label lblPriceLabel;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblSeatsTitle;
        private System.Windows.Forms.FlowLayoutPanel flpSeats;
        private System.Windows.Forms.Label lblSelectedSeat;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.CheckBox chkPayNow;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}