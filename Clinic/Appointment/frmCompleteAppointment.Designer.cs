namespace Clinic.Appointment
{
    partial class frmCompleteAppointment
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
            this.label1 = new System.Windows.Forms.Label();
            this.gbPrescriptionInfo = new System.Windows.Forms.GroupBox();
            this.txtbFrequency = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dTPEndDate = new System.Windows.Forms.DateTimePicker();
            this.dTPStartDate = new System.Windows.Forms.DateTimePicker();
            this.btnSavePrescriptionInfo = new System.Windows.Forms.Button();
            this.txtSpeciallnstruction = new System.Windows.Forms.TextBox();
            this.txtbDosage = new System.Windows.Forms.TextBox();
            this.txtbMedicationName = new System.Windows.Forms.TextBox();
            this.lblPrescriptionID = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gbMedicalRecordInfo = new System.Windows.Forms.GroupBox();
            this.rtxtbAdditionalNotes = new System.Windows.Forms.RichTextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtbDiagnosis = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtbVisitDescription = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lblMedicalRecordPrescriptionID = new System.Windows.Forms.Label();
            this.lblMedicalRecord = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnComplete = new System.Windows.Forms.Button();
            this.ctrlAppointmentCard1 = new Clinic.Appointment.ctrlAppointmentCard();
            this.gbPrescriptionInfo.SuspendLayout();
            this.gbMedicalRecordInfo.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkViolet;
            this.label1.Location = new System.Drawing.Point(286, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(428, 44);
            this.label1.TabIndex = 0;
            this.label1.Text = "Complete Appointment";
            // 
            // gbPrescriptionInfo
            // 
            this.gbPrescriptionInfo.Controls.Add(this.txtbFrequency);
            this.gbPrescriptionInfo.Controls.Add(this.label8);
            this.gbPrescriptionInfo.Controls.Add(this.dTPEndDate);
            this.gbPrescriptionInfo.Controls.Add(this.dTPStartDate);
            this.gbPrescriptionInfo.Controls.Add(this.btnSavePrescriptionInfo);
            this.gbPrescriptionInfo.Controls.Add(this.txtSpeciallnstruction);
            this.gbPrescriptionInfo.Controls.Add(this.txtbDosage);
            this.gbPrescriptionInfo.Controls.Add(this.txtbMedicationName);
            this.gbPrescriptionInfo.Controls.Add(this.lblPrescriptionID);
            this.gbPrescriptionInfo.Controls.Add(this.label7);
            this.gbPrescriptionInfo.Controls.Add(this.label3);
            this.gbPrescriptionInfo.Controls.Add(this.label6);
            this.gbPrescriptionInfo.Controls.Add(this.label5);
            this.gbPrescriptionInfo.Controls.Add(this.label4);
            this.gbPrescriptionInfo.Controls.Add(this.label2);
            this.gbPrescriptionInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbPrescriptionInfo.Location = new System.Drawing.Point(12, 456);
            this.gbPrescriptionInfo.Name = "gbPrescriptionInfo";
            this.gbPrescriptionInfo.Size = new System.Drawing.Size(1001, 222);
            this.gbPrescriptionInfo.TabIndex = 2;
            this.gbPrescriptionInfo.TabStop = false;
            this.gbPrescriptionInfo.Text = "Prescription Information";
            // 
            // txtbFrequency
            // 
            this.txtbFrequency.Location = new System.Drawing.Point(644, 86);
            this.txtbFrequency.Name = "txtbFrequency";
            this.txtbFrequency.Size = new System.Drawing.Size(217, 30);
            this.txtbFrequency.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(511, 89);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(116, 25);
            this.label8.TabIndex = 10;
            this.label8.Text = "Frequency :";
            // 
            // dTPEndDate
            // 
            this.dTPEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dTPEndDate.Location = new System.Drawing.Point(644, 130);
            this.dTPEndDate.Name = "dTPEndDate";
            this.dTPEndDate.Size = new System.Drawing.Size(217, 30);
            this.dTPEndDate.TabIndex = 4;
            // 
            // dTPStartDate
            // 
            this.dTPStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dTPStartDate.Location = new System.Drawing.Point(212, 125);
            this.dTPStartDate.Name = "dTPStartDate";
            this.dTPStartDate.Size = new System.Drawing.Size(217, 30);
            this.dTPStartDate.TabIndex = 3;
            // 
            // btnSavePrescriptionInfo
            // 
            this.btnSavePrescriptionInfo.BackColor = System.Drawing.Color.DarkViolet;
            this.btnSavePrescriptionInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSavePrescriptionInfo.ForeColor = System.Drawing.Color.White;
            this.btnSavePrescriptionInfo.Location = new System.Drawing.Point(698, 161);
            this.btnSavePrescriptionInfo.Name = "btnSavePrescriptionInfo";
            this.btnSavePrescriptionInfo.Size = new System.Drawing.Size(163, 48);
            this.btnSavePrescriptionInfo.TabIndex = 6;
            this.btnSavePrescriptionInfo.Text = "Save";
            this.btnSavePrescriptionInfo.UseVisualStyleBackColor = false;
            this.btnSavePrescriptionInfo.Click += new System.EventHandler(this.btnSavePrescriptionInfo_Click);
            // 
            // txtSpeciallnstruction
            // 
            this.txtSpeciallnstruction.Location = new System.Drawing.Point(212, 161);
            this.txtSpeciallnstruction.Name = "txtSpeciallnstruction";
            this.txtSpeciallnstruction.Size = new System.Drawing.Size(217, 30);
            this.txtSpeciallnstruction.TabIndex = 5;
            // 
            // txtbDosage
            // 
            this.txtbDosage.Location = new System.Drawing.Point(644, 46);
            this.txtbDosage.Name = "txtbDosage";
            this.txtbDosage.Size = new System.Drawing.Size(217, 30);
            this.txtbDosage.TabIndex = 0;
            // 
            // txtbMedicationName
            // 
            this.txtbMedicationName.Location = new System.Drawing.Point(212, 86);
            this.txtbMedicationName.Name = "txtbMedicationName";
            this.txtbMedicationName.Size = new System.Drawing.Size(217, 30);
            this.txtbMedicationName.TabIndex = 1;
            // 
            // lblPrescriptionID
            // 
            this.lblPrescriptionID.AutoSize = true;
            this.lblPrescriptionID.Location = new System.Drawing.Point(181, 41);
            this.lblPrescriptionID.Name = "lblPrescriptionID";
            this.lblPrescriptionID.Size = new System.Drawing.Size(56, 25);
            this.lblPrescriptionID.TabIndex = 6;
            this.lblPrescriptionID.Text = "????";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 86);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(175, 25);
            this.label7.TabIndex = 5;
            this.label7.Text = "Medication Name :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 161);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(186, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Speciallnstructions :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(511, 46);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 25);
            this.label6.TabIndex = 4;
            this.label6.Text = "Dosage :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 125);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(110, 25);
            this.label5.TabIndex = 3;
            this.label5.Text = "Start Date :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(511, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 25);
            this.label4.TabIndex = 2;
            this.label4.Text = "End Date :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 41);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(149, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Prescription ID :";
            // 
            // gbMedicalRecordInfo
            // 
            this.gbMedicalRecordInfo.Controls.Add(this.rtxtbAdditionalNotes);
            this.gbMedicalRecordInfo.Controls.Add(this.label13);
            this.gbMedicalRecordInfo.Controls.Add(this.txtbDiagnosis);
            this.gbMedicalRecordInfo.Controls.Add(this.label11);
            this.gbMedicalRecordInfo.Controls.Add(this.txtbVisitDescription);
            this.gbMedicalRecordInfo.Controls.Add(this.label9);
            this.gbMedicalRecordInfo.Controls.Add(this.lblMedicalRecordPrescriptionID);
            this.gbMedicalRecordInfo.Controls.Add(this.lblMedicalRecord);
            this.gbMedicalRecordInfo.Controls.Add(this.label10);
            this.gbMedicalRecordInfo.Controls.Add(this.label12);
            this.gbMedicalRecordInfo.Enabled = false;
            this.gbMedicalRecordInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbMedicalRecordInfo.Location = new System.Drawing.Point(12, 697);
            this.gbMedicalRecordInfo.Name = "gbMedicalRecordInfo";
            this.gbMedicalRecordInfo.Size = new System.Drawing.Size(1001, 277);
            this.gbMedicalRecordInfo.TabIndex = 6;
            this.gbMedicalRecordInfo.TabStop = false;
            this.gbMedicalRecordInfo.Text = "Medical Record Information";
            // 
            // rtxtbAdditionalNotes
            // 
            this.rtxtbAdditionalNotes.Location = new System.Drawing.Point(212, 137);
            this.rtxtbAdditionalNotes.Name = "rtxtbAdditionalNotes";
            this.rtxtbAdditionalNotes.Size = new System.Drawing.Size(580, 120);
            this.rtxtbAdditionalNotes.TabIndex = 9;
            this.rtxtbAdditionalNotes.Text = "";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(16, 131);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(165, 25);
            this.label13.TabIndex = 17;
            this.label13.Text = "Additional Notes :";
            // 
            // txtbDiagnosis
            // 
            this.txtbDiagnosis.Location = new System.Drawing.Point(732, 83);
            this.txtbDiagnosis.Name = "txtbDiagnosis";
            this.txtbDiagnosis.Size = new System.Drawing.Size(217, 30);
            this.txtbDiagnosis.TabIndex = 8;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(539, 86);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(109, 25);
            this.label11.TabIndex = 16;
            this.label11.Text = "Diagnosis :";
            // 
            // txtbVisitDescription
            // 
            this.txtbVisitDescription.Location = new System.Drawing.Point(732, 44);
            this.txtbVisitDescription.Name = "txtbVisitDescription";
            this.txtbVisitDescription.Size = new System.Drawing.Size(217, 30);
            this.txtbVisitDescription.TabIndex = 7;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(539, 47);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(162, 25);
            this.label9.TabIndex = 12;
            this.label9.Text = "Visit Description :";
            // 
            // lblMedicalRecordPrescriptionID
            // 
            this.lblMedicalRecordPrescriptionID.AutoSize = true;
            this.lblMedicalRecordPrescriptionID.Location = new System.Drawing.Point(207, 83);
            this.lblMedicalRecordPrescriptionID.Name = "lblMedicalRecordPrescriptionID";
            this.lblMedicalRecordPrescriptionID.Size = new System.Drawing.Size(56, 25);
            this.lblMedicalRecordPrescriptionID.TabIndex = 12;
            this.lblMedicalRecordPrescriptionID.Text = "????";
            // 
            // lblMedicalRecord
            // 
            this.lblMedicalRecord.AutoSize = true;
            this.lblMedicalRecord.Location = new System.Drawing.Point(207, 44);
            this.lblMedicalRecord.Name = "lblMedicalRecord";
            this.lblMedicalRecord.Size = new System.Drawing.Size(56, 25);
            this.lblMedicalRecord.TabIndex = 14;
            this.lblMedicalRecord.Text = "????";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(16, 83);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(149, 25);
            this.label10.TabIndex = 11;
            this.label10.Text = "Prescription ID :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(16, 44);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(182, 25);
            this.label12.TabIndex = 13;
            this.label12.Text = "Medical Record ID :";
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Crimson;
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(294, 995);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(163, 48);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnComplete
            // 
            this.btnComplete.BackColor = System.Drawing.Color.DarkViolet;
            this.btnComplete.Enabled = false;
            this.btnComplete.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnComplete.ForeColor = System.Drawing.Color.White;
            this.btnComplete.Location = new System.Drawing.Point(534, 995);
            this.btnComplete.Name = "btnComplete";
            this.btnComplete.Size = new System.Drawing.Size(163, 48);
            this.btnComplete.TabIndex = 10;
            this.btnComplete.Text = "Complete";
            this.btnComplete.UseVisualStyleBackColor = false;
            this.btnComplete.Click += new System.EventHandler(this.btnComplete_Click);
            // 
            // ctrlAppointmentCard1
            // 
            this.ctrlAppointmentCard1.Location = new System.Drawing.Point(12, 67);
            this.ctrlAppointmentCard1.Name = "ctrlAppointmentCard1";
            this.ctrlAppointmentCard1.Size = new System.Drawing.Size(1001, 371);
            this.ctrlAppointmentCard1.TabIndex = 1;
            this.ctrlAppointmentCard1.TabStop = false;
            // 
            // frmCompleteAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1067, 1055);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnComplete);
            this.Controls.Add(this.gbMedicalRecordInfo);
            this.Controls.Add(this.gbPrescriptionInfo);
            this.Controls.Add(this.ctrlAppointmentCard1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmCompleteAppointment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmCompleteAppointment";
            this.Load += new System.EventHandler(this.frmCompleteAppointment_Load);
            this.gbPrescriptionInfo.ResumeLayout(false);
            this.gbPrescriptionInfo.PerformLayout();
            this.gbMedicalRecordInfo.ResumeLayout(false);
            this.gbMedicalRecordInfo.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private ctrlAppointmentCard ctrlAppointmentCard1;
        private System.Windows.Forms.GroupBox gbPrescriptionInfo;
        private System.Windows.Forms.Label lblPrescriptionID;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSpeciallnstruction;
        private System.Windows.Forms.TextBox txtbDosage;
        private System.Windows.Forms.TextBox txtbMedicationName;
        private System.Windows.Forms.Button btnSavePrescriptionInfo;
        private System.Windows.Forms.DateTimePicker dTPEndDate;
        private System.Windows.Forms.DateTimePicker dTPStartDate;
        private System.Windows.Forms.TextBox txtbFrequency;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblMedicalRecordPrescriptionID;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox gbMedicalRecordInfo;
        private System.Windows.Forms.Label lblMedicalRecord;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtbDiagnosis;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtbVisitDescription;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RichTextBox rtxtbAdditionalNotes;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnComplete;
    }
}