namespace Clinic.SystemLogs
{
    partial class frmActivitySystemLogs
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
            this.dGVActivitySystemLogs = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblUsersScreen = new System.Windows.Forms.Label();
            this.lblCountActivitySLogs = new System.Windows.Forms.Label();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dGVActivitySystemLogs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // dGVActivitySystemLogs
            // 
            this.dGVActivitySystemLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVActivitySystemLogs.Location = new System.Drawing.Point(21, 357);
            this.dGVActivitySystemLogs.Name = "dGVActivitySystemLogs";
            this.dGVActivitySystemLogs.RowHeadersWidth = 51;
            this.dGVActivitySystemLogs.RowTemplate.Height = 24;
            this.dGVActivitySystemLogs.Size = new System.Drawing.Size(1317, 366);
            this.dGVActivitySystemLogs.TabIndex = 19;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Clinic.Properties.Resources.log_file;
            this.pictureBox1.Location = new System.Drawing.Point(433, 85);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(382, 237);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 18;
            this.pictureBox1.TabStop = false;
            // 
            // lblUsersScreen
            // 
            this.lblUsersScreen.AutoSize = true;
            this.lblUsersScreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsersScreen.ForeColor = System.Drawing.Color.DarkViolet;
            this.lblUsersScreen.Location = new System.Drawing.Point(386, 9);
            this.lblUsersScreen.Name = "lblUsersScreen";
            this.lblUsersScreen.Size = new System.Drawing.Size(475, 54);
            this.lblUsersScreen.TabIndex = 17;
            this.lblUsersScreen.Text = "Activity System Logs";
            // 
            // lblCountActivitySLogs
            // 
            this.lblCountActivitySLogs.AutoSize = true;
            this.lblCountActivitySLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountActivitySLogs.ForeColor = System.Drawing.Color.Black;
            this.lblCountActivitySLogs.Location = new System.Drawing.Point(16, 744);
            this.lblCountActivitySLogs.Name = "lblCountActivitySLogs";
            this.lblCountActivitySLogs.Size = new System.Drawing.Size(144, 25);
            this.lblCountActivitySLogs.TabIndex = 20;
            this.lblCountActivitySLogs.Text = "Count Logs:- ";
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilterValue.Location = new System.Drawing.Point(213, 307);
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(198, 34);
            this.txtFilterValue.TabIndex = 22;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // cbFilter
            // 
            this.cbFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Location = new System.Drawing.Point(21, 307);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(186, 33);
            this.cbFilter.TabIndex = 21;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // frmActivitySystemLogs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1361, 797);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.lblCountActivitySLogs);
            this.Controls.Add(this.dGVActivitySystemLogs);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblUsersScreen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmActivitySystemLogs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "32";
            this.Text = "frmActivitySystemLogs";
            this.Load += new System.EventHandler(this.frmActivitySystemLogs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVActivitySystemLogs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dGVActivitySystemLogs;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblUsersScreen;
        private System.Windows.Forms.Label lblCountActivitySLogs;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ComboBox cbFilter;
    }
}