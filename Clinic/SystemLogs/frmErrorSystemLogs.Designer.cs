namespace Clinic.SystemLogs
{
    partial class frmErrorSystemLogs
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
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cbFilter = new System.Windows.Forms.ComboBox();
            this.lblCountErrorSLogs = new System.Windows.Forms.Label();
            this.dGVErrorSystemLogs = new System.Windows.Forms.DataGridView();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblErrorSystemLogsScreen = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dGVErrorSystemLogs)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFilterValue.Location = new System.Drawing.Point(207, 332);
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.Size = new System.Drawing.Size(198, 34);
            this.txtFilterValue.TabIndex = 28;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // cbFilter
            // 
            this.cbFilter.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbFilter.FormattingEnabled = true;
            this.cbFilter.Location = new System.Drawing.Point(15, 332);
            this.cbFilter.Name = "cbFilter";
            this.cbFilter.Size = new System.Drawing.Size(186, 33);
            this.cbFilter.TabIndex = 27;
            this.cbFilter.SelectedIndexChanged += new System.EventHandler(this.cbFilter_SelectedIndexChanged);
            // 
            // lblCountErrorSLogs
            // 
            this.lblCountErrorSLogs.AutoSize = true;
            this.lblCountErrorSLogs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCountErrorSLogs.ForeColor = System.Drawing.Color.Black;
            this.lblCountErrorSLogs.Location = new System.Drawing.Point(10, 769);
            this.lblCountErrorSLogs.Name = "lblCountErrorSLogs";
            this.lblCountErrorSLogs.Size = new System.Drawing.Size(144, 25);
            this.lblCountErrorSLogs.TabIndex = 26;
            this.lblCountErrorSLogs.Text = "Count Logs:- ";
            // 
            // dGVErrorSystemLogs
            // 
            this.dGVErrorSystemLogs.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dGVErrorSystemLogs.Location = new System.Drawing.Point(15, 382);
            this.dGVErrorSystemLogs.Name = "dGVErrorSystemLogs";
            this.dGVErrorSystemLogs.RowHeadersWidth = 51;
            this.dGVErrorSystemLogs.RowTemplate.Height = 24;
            this.dGVErrorSystemLogs.Size = new System.Drawing.Size(1317, 366);
            this.dGVErrorSystemLogs.TabIndex = 25;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Clinic.Properties.Resources.log_file;
            this.pictureBox1.Location = new System.Drawing.Point(456, 109);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(382, 237);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 24;
            this.pictureBox1.TabStop = false;
            // 
            // lblErrorSystemLogsScreen
            // 
            this.lblErrorSystemLogsScreen.AutoSize = true;
            this.lblErrorSystemLogsScreen.Font = new System.Drawing.Font("Microsoft Sans Serif", 28.2F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblErrorSystemLogsScreen.ForeColor = System.Drawing.Color.DarkViolet;
            this.lblErrorSystemLogsScreen.Location = new System.Drawing.Point(424, 28);
            this.lblErrorSystemLogsScreen.Name = "lblErrorSystemLogsScreen";
            this.lblErrorSystemLogsScreen.Size = new System.Drawing.Size(428, 54);
            this.lblErrorSystemLogsScreen.TabIndex = 23;
            this.lblErrorSystemLogsScreen.Text = "Error System Logs";
            // 
            // frmErrorSystemLogs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1360, 805);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.cbFilter);
            this.Controls.Add(this.lblCountErrorSLogs);
            this.Controls.Add(this.dGVErrorSystemLogs);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblErrorSystemLogsScreen);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmErrorSystemLogs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Tag = "64";
            this.Text = "frmErrorSystemLogs";
            this.Load += new System.EventHandler(this.frmErrorSystemLogs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dGVErrorSystemLogs)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ComboBox cbFilter;
        private System.Windows.Forms.Label lblCountErrorSLogs;
        private System.Windows.Forms.DataGridView dGVErrorSystemLogs;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblErrorSystemLogsScreen;
    }
}