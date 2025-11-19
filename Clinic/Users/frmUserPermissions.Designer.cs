namespace Clinic.Users
{
    partial class frmUserPermissions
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
            this.lblUpdateUser = new System.Windows.Forms.Label();
            this.ctrlUserCard1 = new Clinic.Users.Controls.ctrlUserCard();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chbPatients = new System.Windows.Forms.CheckBox();
            this.chbDoctors = new System.Windows.Forms.CheckBox();
            this.chbPersons = new System.Windows.Forms.CheckBox();
            this.chbActivitySystemLogs = new System.Windows.Forms.CheckBox();
            this.chbErrorSystemLogs = new System.Windows.Forms.CheckBox();
            this.chbUsers = new System.Windows.Forms.CheckBox();
            this.chbAppointments = new System.Windows.Forms.CheckBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblUpdateUser
            // 
            this.lblUpdateUser.AutoSize = true;
            this.lblUpdateUser.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUpdateUser.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblUpdateUser.Location = new System.Drawing.Point(342, 21);
            this.lblUpdateUser.Name = "lblUpdateUser";
            this.lblUpdateUser.Size = new System.Drawing.Size(349, 46);
            this.lblUpdateUser.TabIndex = 2;
            this.lblUpdateUser.Text = "User Permissions";
            // 
            // ctrlUserCard1
            // 
            this.ctrlUserCard1.Location = new System.Drawing.Point(12, 70);
            this.ctrlUserCard1.Name = "ctrlUserCard1";
            this.ctrlUserCard1.Size = new System.Drawing.Size(1001, 521);
            this.ctrlUserCard1.TabIndex = 3;
            this.ctrlUserCard1.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chbPatients);
            this.groupBox1.Controls.Add(this.chbDoctors);
            this.groupBox1.Controls.Add(this.chbPersons);
            this.groupBox1.Controls.Add(this.chbActivitySystemLogs);
            this.groupBox1.Controls.Add(this.chbErrorSystemLogs);
            this.groupBox1.Controls.Add(this.chbUsers);
            this.groupBox1.Controls.Add(this.chbAppointments);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(44, 597);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(960, 145);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Permissions";
            // 
            // chbPatients
            // 
            this.chbPatients.AutoSize = true;
            this.chbPatients.Location = new System.Drawing.Point(20, 82);
            this.chbPatients.Name = "chbPatients";
            this.chbPatients.Size = new System.Drawing.Size(104, 29);
            this.chbPatients.TabIndex = 1;
            this.chbPatients.Text = "Patients";
            this.chbPatients.UseVisualStyleBackColor = true;
            // 
            // chbDoctors
            // 
            this.chbDoctors.AutoSize = true;
            this.chbDoctors.Location = new System.Drawing.Point(237, 38);
            this.chbDoctors.Name = "chbDoctors";
            this.chbDoctors.Size = new System.Drawing.Size(101, 29);
            this.chbDoctors.TabIndex = 2;
            this.chbDoctors.Text = "Doctors";
            this.chbDoctors.UseVisualStyleBackColor = true;
            // 
            // chbPersons
            // 
            this.chbPersons.AutoSize = true;
            this.chbPersons.Location = new System.Drawing.Point(237, 92);
            this.chbPersons.Name = "chbPersons";
            this.chbPersons.Size = new System.Drawing.Size(106, 29);
            this.chbPersons.TabIndex = 3;
            this.chbPersons.Text = "Persons";
            this.chbPersons.UseVisualStyleBackColor = true;
            // 
            // chbActivitySystemLogs
            // 
            this.chbActivitySystemLogs.AutoSize = true;
            this.chbActivitySystemLogs.Location = new System.Drawing.Point(423, 92);
            this.chbActivitySystemLogs.Name = "chbActivitySystemLogs";
            this.chbActivitySystemLogs.Size = new System.Drawing.Size(215, 29);
            this.chbActivitySystemLogs.TabIndex = 5;
            this.chbActivitySystemLogs.Text = "Activity System Logs";
            this.chbActivitySystemLogs.UseVisualStyleBackColor = true;
            // 
            // chbErrorSystemLogs
            // 
            this.chbErrorSystemLogs.AutoSize = true;
            this.chbErrorSystemLogs.Location = new System.Drawing.Point(659, 65);
            this.chbErrorSystemLogs.Name = "chbErrorSystemLogs";
            this.chbErrorSystemLogs.Size = new System.Drawing.Size(195, 29);
            this.chbErrorSystemLogs.TabIndex = 6;
            this.chbErrorSystemLogs.Text = "Error System Logs";
            this.chbErrorSystemLogs.UseVisualStyleBackColor = true;
            // 
            // chbUsers
            // 
            this.chbUsers.AutoSize = true;
            this.chbUsers.Location = new System.Drawing.Point(423, 38);
            this.chbUsers.Name = "chbUsers";
            this.chbUsers.Size = new System.Drawing.Size(85, 29);
            this.chbUsers.TabIndex = 4;
            this.chbUsers.Text = "Users";
            this.chbUsers.UseVisualStyleBackColor = true;
            // 
            // chbAppointments
            // 
            this.chbAppointments.AutoSize = true;
            this.chbAppointments.Location = new System.Drawing.Point(20, 38);
            this.chbAppointments.Name = "chbAppointments";
            this.chbAppointments.Size = new System.Drawing.Size(154, 29);
            this.chbAppointments.TabIndex = 0;
            this.chbAppointments.Text = "Appointments";
            this.chbAppointments.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Red;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(297, 766);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(164, 56);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.DarkViolet;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(531, 766);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(164, 56);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // frmUserPermissions
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1065, 861);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ctrlUserCard1);
            this.Controls.Add(this.lblUpdateUser);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmUserPermissions";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmUserPermissions";
            this.Load += new System.EventHandler(this.frmUserPermissions_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblUpdateUser;
        private Controls.ctrlUserCard ctrlUserCard1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox chbAppointments;
        private System.Windows.Forms.CheckBox chbPatients;
        private System.Windows.Forms.CheckBox chbDoctors;
        private System.Windows.Forms.CheckBox chbPersons;
        private System.Windows.Forms.CheckBox chbActivitySystemLogs;
        private System.Windows.Forms.CheckBox chbErrorSystemLogs;
        private System.Windows.Forms.CheckBox chbUsers;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnSave;
    }
}