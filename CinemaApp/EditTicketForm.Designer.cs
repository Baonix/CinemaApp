namespace CinemaApp
{
    partial class EditTicketForm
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
            this.lblMovieLabel = new System.Windows.Forms.Label();
            this.lblNameLabel = new System.Windows.Forms.Label();
            this.lblPhoneLabel = new System.Windows.Forms.Label();
            this.lblSeatLabel = new System.Windows.Forms.Label();
            this.txtMovieTitle = new System.Windows.Forms.TextBox();
            this.txtCustomerName = new System.Windows.Forms.TextBox();
            this.txtCustomerPhone = new System.Windows.Forms.TextBox();
            this.txtSeatNumber = new System.Windows.Forms.TextBox();
            this.chkIsPaid = new System.Windows.Forms.CheckBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lblTitle.Location = new System.Drawing.Point(130, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(251, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "РЕДАКТИРОВАНИЕ БИЛЕТА";
            // 
            // lblMovieLabel
            // 
            this.lblMovieLabel.AutoSize = true;
            this.lblMovieLabel.Location = new System.Drawing.Point(30, 50);
            this.lblMovieLabel.Name = "lblMovieLabel";
            this.lblMovieLabel.Size = new System.Drawing.Size(47, 13);
            this.lblMovieLabel.TabIndex = 2;
            this.lblMovieLabel.Text = "Фильм:";
            // 
            // lblNameLabel
            // 
            this.lblNameLabel.AutoSize = true;
            this.lblNameLabel.Location = new System.Drawing.Point(30, 90);
            this.lblNameLabel.Name = "lblNameLabel";
            this.lblNameLabel.Size = new System.Drawing.Size(76, 13);
            this.lblNameLabel.TabIndex = 3;
            this.lblNameLabel.Text = "Имя клиента:";
            // 
            // lblPhoneLabel
            // 
            this.lblPhoneLabel.AutoSize = true;
            this.lblPhoneLabel.Location = new System.Drawing.Point(30, 130);
            this.lblPhoneLabel.Name = "lblPhoneLabel";
            this.lblPhoneLabel.Size = new System.Drawing.Size(55, 13);
            this.lblPhoneLabel.TabIndex = 4;
            this.lblPhoneLabel.Text = "Телефон:";
            // 
            // lblSeatLabel
            // 
            this.lblSeatLabel.AutoSize = true;
            this.lblSeatLabel.Location = new System.Drawing.Point(30, 170);
            this.lblSeatLabel.Name = "lblSeatLabel";
            this.lblSeatLabel.Size = new System.Drawing.Size(42, 13);
            this.lblSeatLabel.TabIndex = 5;
            this.lblSeatLabel.Text = "Место:";
            // 
            // txtMovieTitle
            // 
            this.txtMovieTitle.BackColor = System.Drawing.Color.LightGray;
            this.txtMovieTitle.Location = new System.Drawing.Point(120, 47);
            this.txtMovieTitle.Name = "txtMovieTitle";
            this.txtMovieTitle.ReadOnly = true;
            this.txtMovieTitle.Size = new System.Drawing.Size(250, 20);
            this.txtMovieTitle.TabIndex = 6;
            // 
            // txtCustomerName
            // 
            this.txtCustomerName.Location = new System.Drawing.Point(120, 87);
            this.txtCustomerName.Name = "txtCustomerName";
            this.txtCustomerName.Size = new System.Drawing.Size(250, 20);
            this.txtCustomerName.TabIndex = 7;
            // 
            // txtCustomerPhone
            // 
            this.txtCustomerPhone.Location = new System.Drawing.Point(120, 127);
            this.txtCustomerPhone.Name = "txtCustomerPhone";
            this.txtCustomerPhone.Size = new System.Drawing.Size(250, 20);
            this.txtCustomerPhone.TabIndex = 8;
            // 
            // txtSeatNumber
            // 
            this.txtSeatNumber.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSeatNumber.Location = new System.Drawing.Point(120, 167);
            this.txtSeatNumber.MaxLength = 3;
            this.txtSeatNumber.Name = "txtSeatNumber";
            this.txtSeatNumber.Size = new System.Drawing.Size(80, 20);
            this.txtSeatNumber.TabIndex = 9;
            // 
            // chkIsPaid
            // 
            this.chkIsPaid.AutoSize = true;
            this.chkIsPaid.Location = new System.Drawing.Point(120, 210);
            this.chkIsPaid.Name = "chkIsPaid";
            this.chkIsPaid.Size = new System.Drawing.Size(100, 17);
            this.chkIsPaid.TabIndex = 10;
            this.chkIsPaid.Text = "Билет оплачен";
            this.chkIsPaid.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.LightGreen;
            this.btnSave.Location = new System.Drawing.Point(150, 260);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(100, 30);
            this.btnSave.TabIndex = 11;
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.LightPink;
            this.btnCancel.Location = new System.Drawing.Point(270, 260);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(100, 30);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = false;
            // 
            // EditTicketForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 311);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.chkIsPaid);
            this.Controls.Add(this.txtSeatNumber);
            this.Controls.Add(this.txtCustomerPhone);
            this.Controls.Add(this.txtCustomerName);
            this.Controls.Add(this.txtMovieTitle);
            this.Controls.Add(this.lblSeatLabel);
            this.Controls.Add(this.lblPhoneLabel);
            this.Controls.Add(this.lblNameLabel);
            this.Controls.Add(this.lblMovieLabel);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "EditTicketForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Редактирование билета";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblMovieLabel;
        private System.Windows.Forms.Label lblNameLabel;
        private System.Windows.Forms.Label lblPhoneLabel;
        private System.Windows.Forms.Label lblSeatLabel;
        private System.Windows.Forms.TextBox txtMovieTitle;
        private System.Windows.Forms.TextBox txtCustomerName;
        private System.Windows.Forms.TextBox txtCustomerPhone;
        private System.Windows.Forms.TextBox txtSeatNumber;
        private System.Windows.Forms.CheckBox chkIsPaid;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}