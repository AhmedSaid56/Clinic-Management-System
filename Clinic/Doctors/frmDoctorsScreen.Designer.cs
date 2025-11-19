namespace Clinic.Doctors
{
    partial class frmDoctorsScreen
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
            this.lblCountDoctors = new System.Windows.Forms.Label();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.btnAddNewDoctor = new System.Windows.Forms.Button();
            this.dGVDoctors = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblDoctorsScreen = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.DoctorInfoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateDoctorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteDoctorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGVDoctors)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCountDoctors
            // 
            this.lblCountDoctors.AutoSize = true;
            this.lblCountDoctors.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountDoctors.ForeColor = System.Drawing.Color.Black;
            this.lblCountDoctors.Location = new System.Drawing.Point(6, 724);
            this.lblCountDoctors.Name = "lblCountDoctors";
            this.lblCountDoctors.Size = new System.Drawing.Size(171, 25);
            this.lblCountDoctors.TabIndex = 25;
            this.lblCountDoctors.Text = "Count Doctors:- ";
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilterValue.Location = new System.Drawing.Point(203, 283);
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(198, 34);
            this.txtFilterValue.TabIndex = 24;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // cbFilter
            // 
            this.cbFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Location = new System.Drawing.Point(11, 283);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(186, 33);
            this.cbFilter.TabIndex = 23;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::Clinic.Properties.Resources.doctor;
            this.pictureBox2.Location = new System.Drawing.Point(1006, 271);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(75, 54);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 22;
            this.pictureBox2.TabStop = false;
            // 
            // btnAddNewDoctor
            // 
            this.btnAddNewDoctor.BackColor = System.Drawing.Color.DarkViolet;
            this.btnAddNewDoctor.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddNewDoctor.ForeColor = System.Drawing.Color.White;
            this.btnAddNewDoctor.Location = new System.Drawing.Point(1087, 271);
            this.btnAddNewDoctor.Name = "btnAddNewDoctor";
            this.btnAddNewDoctor.Size = new System.Drawing.Size(209, 54);
            this.btnAddNewDoctor.TabIndex = 21;
            this.btnAddNewDoctor.Text = "Add New User";
            this.btnAddNewDoctor.UseVisualStyleBackColor = false;
            this.btnAddNewDoctor.Click += new System.EventHandler(this.btnAddNewDoctor_Click);
            // 
            // dGVDoctors
            // 
            this.dGVDoctors.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVDoctors.Location = new System.Drawing.Point(11, 342);
            this.dGVDoctors.Name = "dGVDoctors";
            this.dGVDoctors.RowHeadersWidth = 51;
            this.dGVDoctors.RowTemplate.Height = 24;
            this.dGVDoctors.Size = new System.Drawing.Size(1285, 366);
            this.dGVDoctors.TabIndex = 20;
            this.dGVDoctors.MouseDown += new System.Windows.Forms.MouseEventHandler(this.dGVDoctors_MouseDown);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Clinic.Properties.Resources.doctor;
            this.pictureBox1.Location = new System.Drawing.Point(423, 70);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(382, 237);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 19;
            this.pictureBox1.TabStop = false;
            // 
            // lblDoctorsScreen
            // 
            this.lblDoctorsScreen.AutoSize = true;
            this.lblDoctorsScreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDoctorsScreen.ForeColor = System.Drawing.Color.DarkViolet;
            this.lblDoctorsScreen.Location = new System.Drawing.Point(436, 1);
            this.lblDoctorsScreen.Name = "lblDoctorsScreen";
            this.lblDoctorsScreen.Size = new System.Drawing.Size(381, 54);
            this.lblDoctorsScreen.TabIndex = 18;
            this.lblDoctorsScreen.Text = "Manage Doctors";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.DoctorInfoToolStripMenuItem,
            this.updateDoctorToolStripMenuItem,
            this.deleteDoctorToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 100);
            // 
            // DoctorInfoToolStripMenuItem
            // 
            this.DoctorInfoToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DoctorInfoToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.DoctorInfoToolStripMenuItem.Image = global::Clinic.Properties.Resources.user__1_;
            this.DoctorInfoToolStripMenuItem.Name = "DoctorInfoToolStripMenuItem";
            this.DoctorInfoToolStripMenuItem.Size = new System.Drawing.Size(180, 32);
            this.DoctorInfoToolStripMenuItem.Text = "Show Info";
            this.DoctorInfoToolStripMenuItem.Click += new System.EventHandler(this.DoctorInfoToolStripMenuItem_Click);
            // 
            // updateDoctorToolStripMenuItem
            // 
            this.updateDoctorToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateDoctorToolStripMenuItem.ForeColor = System.Drawing.Color.DarkViolet;
            this.updateDoctorToolStripMenuItem.Image = global::Clinic.Properties.Resources.Update_Person;
            this.updateDoctorToolStripMenuItem.Name = "updateDoctorToolStripMenuItem";
            this.updateDoctorToolStripMenuItem.Size = new System.Drawing.Size(180, 32);
            this.updateDoctorToolStripMenuItem.Text = "Update";
            this.updateDoctorToolStripMenuItem.Click += new System.EventHandler(this.updateDoctorToolStripMenuItem_Click);
            // 
            // deleteDoctorToolStripMenuItem
            // 
            this.deleteDoctorToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteDoctorToolStripMenuItem.ForeColor = System.Drawing.Color.Crimson;
            this.deleteDoctorToolStripMenuItem.Image = global::Clinic.Properties.Resources.delete_friend;
            this.deleteDoctorToolStripMenuItem.Name = "deleteDoctorToolStripMenuItem";
            this.deleteDoctorToolStripMenuItem.Size = new System.Drawing.Size(180, 32);
            this.deleteDoctorToolStripMenuItem.Text = "Delete";
            this.deleteDoctorToolStripMenuItem.Click += new System.EventHandler(this.deleteDoctorToolStripMenuItem_Click);
            // 
            // frmDoctorsScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1323, 753);
            this.Controls.Add(this.lblCountDoctors);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.btnAddNewDoctor);
            this.Controls.Add(this.dGVDoctors);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblDoctorsScreen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmDoctorsScreen";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "4";
            this.Text = "frmDoctorsScreen";
            this.Load += new System.EventHandler(this.frmDoctorsScreen_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dGVDoctors)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCountDoctors;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button btnAddNewDoctor;
        private System.Windows.Forms.DataGridView dGVDoctors;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblDoctorsScreen;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem DoctorInfoToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateDoctorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem deleteDoctorToolStripMenuItem;
    }
}