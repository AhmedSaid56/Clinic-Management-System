namespace Clinic.Appointment
{
    partial class frmAppointmentScreen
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAppointmentScreen));
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.lblFilterBy = new System.Windows.Forms.Label();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.lblCountAppointments = new System.Windows.Forms.Label();
            this.btnAddNewAppointment = new System.Windows.Forms.Button();
            this.dGVAppointments = new System.Windows.Forms.DataGridView();
            this.lblPersonsScreen = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.AppointmentShowInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ConfirmAppointmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CompleteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.RescheduledToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.CancelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.DeleteAppointmentToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.dGVAppointments)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilterValue.Location = new System.Drawing.Point(218, 287);
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(198, 30);
            this.txtFilterValue.TabIndex = 2;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // lblFilterBy
            // 
            this.lblFilterBy.AutoSize = true;
            this.lblFilterBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFilterBy.ForeColor = System.Drawing.Color.Black;
            this.lblFilterBy.Location = new System.Drawing.Point(5, 255);
            this.lblFilterBy.Name = "lblFilterBy";
            this.lblFilterBy.Size = new System.Drawing.Size(110, 25);
            this.lblFilterBy.TabIndex = 17;
            this.lblFilterBy.Text = "Filter By : ";
            // 
            // cbFilter
            // 
            this.cbFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Location = new System.Drawing.Point(10, 287);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(202, 33);
            this.cbFilter.TabIndex = 1;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // lblCountAppointments
            // 
            this.lblCountAppointments.AutoSize = true;
            this.lblCountAppointments.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountAppointments.ForeColor = System.Drawing.Color.Black;
            this.lblCountAppointments.Location = new System.Drawing.Point(5, 772);
            this.lblCountAppointments.Name = "lblCountAppointments";
            this.lblCountAppointments.Size = new System.Drawing.Size(165, 25);
            this.lblCountAppointments.TabIndex = 15;
            this.lblCountAppointments.Text = "Count Perons:- ";
            // 
            // btnAddNewAppointment
            // 
            this.btnAddNewAppointment.BackColor = System.Drawing.Color.DarkViolet;
            this.btnAddNewAppointment.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewAppointment.ForeColor = System.Drawing.Color.White;
            this.btnAddNewAppointment.Location = new System.Drawing.Point(1035, 275);
            this.btnAddNewAppointment.Name = "btnAddNewAppointment";
            this.btnAddNewAppointment.Size = new System.Drawing.Size(260, 54);
            this.btnAddNewAppointment.TabIndex = 0;
            this.btnAddNewAppointment.Text = "Add New Appointment";
            this.btnAddNewAppointment.UseVisualStyleBackColor = false;
            this.btnAddNewAppointment.Click += new System.EventHandler(this.btnAddNewAppointment_Click);
            // 
            // dGVAppointments
            // 
            this.dGVAppointments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVAppointments.Location = new System.Drawing.Point(10, 346);
            this.dGVAppointments.Name = "dGVAppointments";
            this.dGVAppointments.RowHeadersWidth = 51;
            this.dGVAppointments.RowTemplate.Height = 24;
            this.dGVAppointments.Size = new System.Drawing.Size(1285, 403);
            this.dGVAppointments.TabIndex = 12;
            this.dGVAppointments.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dGVAppointments_MouseDown);
            // 
            // lblPersonsScreen
            // 
            this.lblPersonsScreen.AutoSize = true;
            this.lblPersonsScreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPersonsScreen.ForeColor = System.Drawing.Color.DarkViolet;
            this.lblPersonsScreen.Location = new System.Drawing.Point(364, 9);
            this.lblPersonsScreen.Name = "lblPersonsScreen";
            this.lblPersonsScreen.Size = new System.Drawing.Size(509, 54);
            this.lblPersonsScreen.TabIndex = 10;
            this.lblPersonsScreen.Text = "Manage Appointments";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.AppointmentShowInfoToolStripMenuItem,
            this.ConfirmAppointmentToolStripMenuItem,
            this.CompleteToolStripMenuItem,
            this.RescheduledToolStripMenuItem,
            this.CancelToolStripMenuItem,
            this.DeleteAppointmentToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(205, 196);
            // 
            // AppointmentShowInfoToolStripMenuItem
            // 
            this.AppointmentShowInfoToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AppointmentShowInfoToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.AppointmentShowInfoToolStripMenuItem.Image = global::Clinic.Properties.Resources.medical_appointment;
            this.AppointmentShowInfoToolStripMenuItem.Name = "AppointmentShowInfoToolStripMenuItem";
            this.AppointmentShowInfoToolStripMenuItem.Size = new System.Drawing.Size(204, 32);
            this.AppointmentShowInfoToolStripMenuItem.Text = "Show Info";
            this.AppointmentShowInfoToolStripMenuItem.Click += new System.EventHandler(this.AppointmentShowInfoToolStripMenuItem_Click);
            // 
            // ConfirmAppointmentToolStripMenuItem
            // 
            this.ConfirmAppointmentToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ConfirmAppointmentToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.ConfirmAppointmentToolStripMenuItem.Image = global::Clinic.Properties.Resources.appointment__1_;
            this.ConfirmAppointmentToolStripMenuItem.Name = "ConfirmAppointmentToolStripMenuItem";
            this.ConfirmAppointmentToolStripMenuItem.Size = new System.Drawing.Size(204, 32);
            this.ConfirmAppointmentToolStripMenuItem.Text = "Confirm";
            this.ConfirmAppointmentToolStripMenuItem.Click += new System.EventHandler(this.ConfirmAppointmentToolStripMenuItem_Click);
            // 
            // CompleteToolStripMenuItem
            // 
            this.CompleteToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CompleteToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.CompleteToolStripMenuItem.Image = global::Clinic.Properties.Resources.appointment__2_;
            this.CompleteToolStripMenuItem.Name = "CompleteToolStripMenuItem";
            this.CompleteToolStripMenuItem.Size = new System.Drawing.Size(204, 32);
            this.CompleteToolStripMenuItem.Text = "Complete";
            this.CompleteToolStripMenuItem.Click += new System.EventHandler(this.CompleteToolStripMenuItem_Click);
            // 
            // RescheduledToolStripMenuItem
            // 
            this.RescheduledToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RescheduledToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.RescheduledToolStripMenuItem.Image = global::Clinic.Properties.Resources.medical_appointment__1_;
            this.RescheduledToolStripMenuItem.Name = "RescheduledToolStripMenuItem";
            this.RescheduledToolStripMenuItem.Size = new System.Drawing.Size(204, 32);
            this.RescheduledToolStripMenuItem.Text = "Rescheduled";
            this.RescheduledToolStripMenuItem.Click += new System.EventHandler(this.RescheduledToolStripMenuItem_Click);
            // 
            // CancelToolStripMenuItem
            // 
            this.CancelToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CancelToolStripMenuItem.ForeColor = System.Drawing.Color.Magenta;
            this.CancelToolStripMenuItem.Image = global::Clinic.Properties.Resources.appointment__3_;
            this.CancelToolStripMenuItem.Name = "CancelToolStripMenuItem";
            this.CancelToolStripMenuItem.Size = new System.Drawing.Size(204, 32);
            this.CancelToolStripMenuItem.Text = "Cancel";
            this.CancelToolStripMenuItem.Click += new System.EventHandler(this.CancelToolStripMenuItem_Click);
            // 
            // DeleteAppointmentToolStripMenuItem
            // 
            this.DeleteAppointmentToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteAppointmentToolStripMenuItem.ForeColor = System.Drawing.Color.Crimson;
            this.DeleteAppointmentToolStripMenuItem.Image = global::Clinic.Properties.Resources.delete;
            this.DeleteAppointmentToolStripMenuItem.Name = "DeleteAppointmentToolStripMenuItem";
            this.DeleteAppointmentToolStripMenuItem.Size = new System.Drawing.Size(204, 32);
            this.DeleteAppointmentToolStripMenuItem.Text = "Delete";
            this.DeleteAppointmentToolStripMenuItem.Click += new System.EventHandler(this.deleteAppointmentToolStripMenuItem_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Clinic.Properties.Resources.medical_appointment;
            this.pictureBox2.Location = new System.Drawing.Point(954, 275);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(75, 54);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 14;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Clinic.Properties.Resources.medical_appointment;
            this.pictureBox1.Location = new System.Drawing.Point(422, 74);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(382, 237);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 11;
            this.pictureBox1.TabStop = false;
            // 
            // frmAppointmentScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1307, 816);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.lblFilterBy);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.lblCountAppointments);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnAddNewAppointment);
            this.Controls.Add(this.dGVAppointments);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblPersonsScreen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmAppointmentScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "1";
            this.Text = "AppointmentScreen";
            this.Load += new System.EventHandler(this.frmAppointmentScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVAppointments)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Label lblFilterBy;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.Label lblCountAppointments;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnAddNewAppointment;
        private System.Windows.Forms.DataGridView dGVAppointments;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblPersonsScreen;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem AppointmentShowInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ConfirmAppointmentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem DeleteAppointmentToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CompleteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CancelToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem RescheduledToolStripMenuItem;
    }
}