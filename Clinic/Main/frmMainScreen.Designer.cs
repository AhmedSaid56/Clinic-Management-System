namespace Clinic.Main
{
    partial class frmMainScreen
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainScreen));
            this.btAppointments = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblUserFirstName = new System.Windows.Forms.Label();
            this.cmsSettings = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateCurrentUserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.currentUserInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.updateCToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ActivitySystemLogsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.errorSystemLogsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.btnPatients = new System.Windows.Forms.Button();
            this.btnPersons = new System.Windows.Forms.Button();
            this.btnDoctors = new System.Windows.Forms.Button();
            this.pbMainUserImage = new System.Windows.Forms.PictureBox();
            this.pictureBox7 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.cmsSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbMainUserImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // btAppointments
            // 
            this.btAppointments.BackColor = System.Drawing.Color.DarkViolet;
            this.btAppointments.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btAppointments.FlatAppearance.BorderSize = 2;
            this.btAppointments.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btAppointments.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btAppointments.ForeColor = System.Drawing.Color.White;
            this.btAppointments.Location = new System.Drawing.Point(70, 12);
            this.btAppointments.Name = "btAppointments";
            this.btAppointments.Size = new System.Drawing.Size(185, 53);
            this.btAppointments.TabIndex = 0;
            this.btAppointments.Text = "Appointments";
            this.btAppointments.UseVisualStyleBackColor = false;
            this.btAppointments.Click += new System.EventHandler(this.btAppointments_Click);
            // 
            // btnSettings
            // 
            this.btnSettings.BackColor = System.Drawing.Color.Indigo;
            this.btnSettings.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnSettings.FlatAppearance.BorderSize = 2;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.ForeColor = System.Drawing.Color.White;
            this.btnSettings.Location = new System.Drawing.Point(1008, 12);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(214, 53);
            this.btnSettings.TabIndex = 4;
            this.btnSettings.Text = "Settings";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(-10, 68);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 16);
            this.label1.TabIndex = 9;
            // 
            // lblUserFirstName
            // 
            this.lblUserFirstName.AutoSize = true;
            this.lblUserFirstName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserFirstName.Location = new System.Drawing.Point(1353, 26);
            this.lblUserFirstName.Name = "lblUserFirstName";
            this.lblUserFirstName.Size = new System.Drawing.Size(161, 25);
            this.lblUserFirstName.TabIndex = 15;
            this.lblUserFirstName.Text = "User FirstName";
            // 
            // cmsSettings
            // 
            this.cmsSettings.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsSettings.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateCurrentUserToolStripMenuItem,
            this.updateCToolStripMenuItem,
            this.ActivitySystemLogsToolStripMenuItem,
            this.errorSystemLogsToolStripMenuItem,
            this.logOutToolStripMenuItem});
            this.cmsSettings.Name = "cmsAccountSettings";
            this.cmsSettings.Size = new System.Drawing.Size(269, 164);
            // 
            // updateCurrentUserToolStripMenuItem
            // 
            this.updateCurrentUserToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.currentUserInfoToolStripMenuItem,
            this.changePasswordToolStripMenuItem1});
            this.updateCurrentUserToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateCurrentUserToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.updateCurrentUserToolStripMenuItem.Name = "updateCurrentUserToolStripMenuItem";
            this.updateCurrentUserToolStripMenuItem.Size = new System.Drawing.Size(268, 32);
            this.updateCurrentUserToolStripMenuItem.Text = "Account Settings";
            // 
            // currentUserInfoToolStripMenuItem
            // 
            this.currentUserInfoToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.currentUserInfoToolStripMenuItem.Name = "currentUserInfoToolStripMenuItem";
            this.currentUserInfoToolStripMenuItem.Size = new System.Drawing.Size(258, 32);
            this.currentUserInfoToolStripMenuItem.Text = "Current User Info";
            this.currentUserInfoToolStripMenuItem.Click += new System.EventHandler(this.currentUserInfoToolStripMenuItem_Click);
            // 
            // changePasswordToolStripMenuItem1
            // 
            this.changePasswordToolStripMenuItem1.ForeColor = System.Drawing.Color.Indigo;
            this.changePasswordToolStripMenuItem1.Name = "changePasswordToolStripMenuItem1";
            this.changePasswordToolStripMenuItem1.Size = new System.Drawing.Size(258, 32);
            this.changePasswordToolStripMenuItem1.Text = "Change Password";
            this.changePasswordToolStripMenuItem1.Click += new System.EventHandler(this.changePasswordToolStripMenuItem1_Click);
            // 
            // updateCToolStripMenuItem
            // 
            this.updateCToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateCToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.updateCToolStripMenuItem.Name = "updateCToolStripMenuItem";
            this.updateCToolStripMenuItem.Size = new System.Drawing.Size(268, 32);
            this.updateCToolStripMenuItem.Text = "Users";
            this.updateCToolStripMenuItem.Click += new System.EventHandler(this.updateCToolStripMenuItem_Click);
            // 
            // ActivitySystemLogsToolStripMenuItem
            // 
            this.ActivitySystemLogsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ActivitySystemLogsToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.ActivitySystemLogsToolStripMenuItem.Name = "ActivitySystemLogsToolStripMenuItem";
            this.ActivitySystemLogsToolStripMenuItem.Size = new System.Drawing.Size(268, 32);
            this.ActivitySystemLogsToolStripMenuItem.Text = "Activity System Logs";
            this.ActivitySystemLogsToolStripMenuItem.Click += new System.EventHandler(this.ActivitySystemLogsToolStripMenuItem_Click);
            // 
            // errorSystemLogsToolStripMenuItem
            // 
            this.errorSystemLogsToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorSystemLogsToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.errorSystemLogsToolStripMenuItem.Name = "errorSystemLogsToolStripMenuItem";
            this.errorSystemLogsToolStripMenuItem.Size = new System.Drawing.Size(268, 32);
            this.errorSystemLogsToolStripMenuItem.Text = "Error System Logs";
            this.errorSystemLogsToolStripMenuItem.Click += new System.EventHandler(this.errorSystemLogsToolStripMenuItem_Click);
            // 
            // logOutToolStripMenuItem
            // 
            this.logOutToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logOutToolStripMenuItem.ForeColor = System.Drawing.Color.Red;
            this.logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            this.logOutToolStripMenuItem.Size = new System.Drawing.Size(268, 32);
            this.logOutToolStripMenuItem.Text = "Log Out";
            this.logOutToolStripMenuItem.Click += new System.EventHandler(this.logOutToolStripMenuItem_Click);
            // 
            // btnPatients
            // 
            this.btnPatients.BackColor = System.Drawing.Color.DarkViolet;
            this.btnPatients.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnPatients.FlatAppearance.BorderSize = 2;
            this.btnPatients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPatients.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPatients.ForeColor = System.Drawing.Color.White;
            this.btnPatients.Location = new System.Drawing.Point(331, 12);
            this.btnPatients.Name = "btnPatients";
            this.btnPatients.Size = new System.Drawing.Size(167, 53);
            this.btnPatients.TabIndex = 1;
            this.btnPatients.Text = "Patients";
            this.btnPatients.UseVisualStyleBackColor = false;
            this.btnPatients.Click += new System.EventHandler(this.btnPatients_Click);
            // 
            // btnPersons
            // 
            this.btnPersons.BackColor = System.Drawing.Color.DarkViolet;
            this.btnPersons.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnPersons.FlatAppearance.BorderSize = 2;
            this.btnPersons.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPersons.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPersons.ForeColor = System.Drawing.Color.White;
            this.btnPersons.Location = new System.Drawing.Point(817, 12);
            this.btnPersons.Name = "btnPersons";
            this.btnPersons.Size = new System.Drawing.Size(167, 53);
            this.btnPersons.TabIndex = 3;
            this.btnPersons.Text = "Persons";
            this.btnPersons.UseVisualStyleBackColor = false;
            this.btnPersons.Click += new System.EventHandler(this.btnPersons_Click);
            // 
            // btnDoctors
            // 
            this.btnDoctors.BackColor = System.Drawing.Color.DarkViolet;
            this.btnDoctors.FlatAppearance.BorderColor = System.Drawing.Color.Gold;
            this.btnDoctors.FlatAppearance.BorderSize = 2;
            this.btnDoctors.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDoctors.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDoctors.ForeColor = System.Drawing.Color.White;
            this.btnDoctors.Location = new System.Drawing.Point(574, 12);
            this.btnDoctors.Name = "btnDoctors";
            this.btnDoctors.Size = new System.Drawing.Size(167, 53);
            this.btnDoctors.TabIndex = 2;
            this.btnDoctors.Text = "Doctors";
            this.btnDoctors.UseVisualStyleBackColor = false;
            this.btnDoctors.Click += new System.EventHandler(this.btnDoctors_Click);
            // 
            // pbMainUserImage
            // 
            this.pbMainUserImage.Image = global::Clinic.Properties.Resources.user__1_;
            this.pbMainUserImage.Location = new System.Drawing.Point(1283, 12);
            this.pbMainUserImage.Name = "pbMainUserImage";
            this.pbMainUserImage.Size = new System.Drawing.Size(64, 53);
            this.pbMainUserImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbMainUserImage.TabIndex = 23;
            this.pbMainUserImage.TabStop = false;
            // 
            // pictureBox7
            // 
            this.pictureBox7.Image = global::Clinic.Properties.Resources.doctor;
            this.pictureBox7.Location = new System.Drawing.Point(504, 12);
            this.pictureBox7.Name = "pictureBox7";
            this.pictureBox7.Size = new System.Drawing.Size(64, 53);
            this.pictureBox7.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox7.TabIndex = 21;
            this.pictureBox7.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = global::Clinic.Properties.Resources.user__1_;
            this.pictureBox3.Location = new System.Drawing.Point(747, 12);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(64, 53);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 19;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = global::Clinic.Properties.Resources.patient;
            this.pictureBox6.Location = new System.Drawing.Point(261, 12);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(64, 53);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 17;
            this.pictureBox6.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Clinic.Properties.Resources.medical_appointment;
            this.pictureBox2.Location = new System.Drawing.Point(3, 12);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(64, 53);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Image = global::Clinic.Properties.Resources.Version_1_0;
            this.pictureBox1.Location = new System.Drawing.Point(-7, 77);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(1754, 766);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // frmMainScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1746, 836);
            this.Controls.Add(this.pbMainUserImage);
            this.Controls.Add(this.btnDoctors);
            this.Controls.Add(this.pictureBox7);
            this.Controls.Add(this.btnPersons);
            this.Controls.Add(this.pictureBox3);
            this.Controls.Add(this.btnPatients);
            this.Controls.Add(this.pictureBox6);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.lblUserFirstName);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSettings);
            this.Controls.Add(this.btAppointments);
            this.Controls.Add(this.pictureBox1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmMainScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Main";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.MainScreen_Load);
            this.cmsSettings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbMainUserImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btAppointments;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblUserFirstName;
        private System.Windows.Forms.ContextMenuStrip cmsSettings;
        private System.Windows.Forms.ToolStripMenuItem updateCurrentUserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateCToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ActivitySystemLogsToolStripMenuItem;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnPatients;
        private System.Windows.Forms.PictureBox pictureBox6;
        private System.Windows.Forms.Button btnPersons;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Button btnDoctors;
        private System.Windows.Forms.PictureBox pictureBox7;
        private System.Windows.Forms.ToolStripMenuItem logOutToolStripMenuItem;
        public  System.Windows.Forms.PictureBox pbMainUserImage;
        private System.Windows.Forms.ToolStripMenuItem currentUserInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem errorSystemLogsToolStripMenuItem;
    }
}