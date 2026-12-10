namespace DVLD_Desktop_Net8.Applications.Renew_Local_License
{
    partial class fmRenewLocalDrivingLicenseApplication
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmRenewLocalDrivingLicenseApplication));
            label1 = new Label();
            ctrlDriverLicenseInfoWithFilter1 = new DVLD_Desktop_Net8.License.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            gpApplicationInfo = new GroupBox();
            txtNotes = new TextBox();
            lblTotalFees = new Label();
            lblLicenseFees = new Label();
            lblApplicationFees = new Label();
            lblExpirationDate = new Label();
            lblIssueDate = new Label();
            lblApplicationDate = new Label();
            lblCreatedByUser = new Label();
            lblOldLicenseID = new Label();
            lblRenewedLicenseID = new Label();
            lblApplicationID = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            llShowLicenseHistory = new Label();
            llShowLicenseInfo = new Label();
            btClose = new Button();
            btRenewLicense = new Button();
            gpApplicationInfo.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(243, 9);
            label1.Name = "label1";
            label1.Size = new Size(424, 37);
            label1.TabIndex = 0;
            label1.Text = "Renew License Application";
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.BackColor = Color.White;
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(3, 38);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(868, 341);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 1;
            // 
            // gpApplicationInfo
            // 
            gpApplicationInfo.Controls.Add(txtNotes);
            gpApplicationInfo.Controls.Add(lblTotalFees);
            gpApplicationInfo.Controls.Add(lblLicenseFees);
            gpApplicationInfo.Controls.Add(lblApplicationFees);
            gpApplicationInfo.Controls.Add(lblExpirationDate);
            gpApplicationInfo.Controls.Add(lblIssueDate);
            gpApplicationInfo.Controls.Add(lblApplicationDate);
            gpApplicationInfo.Controls.Add(lblCreatedByUser);
            gpApplicationInfo.Controls.Add(lblOldLicenseID);
            gpApplicationInfo.Controls.Add(lblRenewedLicenseID);
            gpApplicationInfo.Controls.Add(lblApplicationID);
            gpApplicationInfo.Controls.Add(label12);
            gpApplicationInfo.Controls.Add(label11);
            gpApplicationInfo.Controls.Add(label10);
            gpApplicationInfo.Controls.Add(label9);
            gpApplicationInfo.Controls.Add(label8);
            gpApplicationInfo.Controls.Add(label7);
            gpApplicationInfo.Controls.Add(label6);
            gpApplicationInfo.Controls.Add(label5);
            gpApplicationInfo.Controls.Add(label4);
            gpApplicationInfo.Controls.Add(label3);
            gpApplicationInfo.Controls.Add(label2);
            gpApplicationInfo.Font = new Font("Microsoft Sans Serif", 12F);
            gpApplicationInfo.Location = new Point(3, 374);
            gpApplicationInfo.Name = "gpApplicationInfo";
            gpApplicationInfo.Size = new Size(856, 216);
            gpApplicationInfo.TabIndex = 2;
            gpApplicationInfo.TabStop = false;
            gpApplicationInfo.Text = "Application New License Info";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(183, 163);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(548, 40);
            txtNotes.TabIndex = 21;
            // 
            // lblTotalFees
            // 
            lblTotalFees.AutoSize = true;
            lblTotalFees.Location = new Point(638, 136);
            lblTotalFees.Name = "lblTotalFees";
            lblTotalFees.Size = new Size(44, 20);
            lblTotalFees.TabIndex = 20;
            lblTotalFees.Text = "[$$$]";
            // 
            // lblLicenseFees
            // 
            lblLicenseFees.AutoSize = true;
            lblLicenseFees.Location = new Point(186, 140);
            lblLicenseFees.Name = "lblLicenseFees";
            lblLicenseFees.Size = new Size(44, 20);
            lblLicenseFees.TabIndex = 19;
            lblLicenseFees.Text = "[$$$]";
            // 
            // lblApplicationFees
            // 
            lblApplicationFees.AutoSize = true;
            lblApplicationFees.Location = new Point(186, 109);
            lblApplicationFees.Name = "lblApplicationFees";
            lblApplicationFees.Size = new Size(44, 20);
            lblApplicationFees.TabIndex = 18;
            lblApplicationFees.Text = "[$$$]";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(634, 83);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(97, 20);
            lblExpirationDate.TabIndex = 17;
            lblExpirationDate.Text = "[??/??/????]";
            // 
            // lblIssueDate
            // 
            lblIssueDate.AutoSize = true;
            lblIssueDate.Location = new Point(186, 83);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(97, 20);
            lblIssueDate.TabIndex = 16;
            lblIssueDate.Text = "[??/??/????]";
            // 
            // lblApplicationDate
            // 
            lblApplicationDate.AutoSize = true;
            lblApplicationDate.Location = new Point(186, 55);
            lblApplicationDate.Name = "lblApplicationDate";
            lblApplicationDate.Size = new Size(97, 20);
            lblApplicationDate.TabIndex = 15;
            lblApplicationDate.Text = "[??/??/????]";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(634, 109);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(53, 20);
            lblCreatedByUser.TabIndex = 14;
            lblCreatedByUser.Text = "[????]";
            // 
            // lblOldLicenseID
            // 
            lblOldLicenseID.AutoSize = true;
            lblOldLicenseID.Location = new Point(634, 55);
            lblOldLicenseID.Name = "lblOldLicenseID";
            lblOldLicenseID.Size = new Size(53, 20);
            lblOldLicenseID.TabIndex = 13;
            lblOldLicenseID.Text = "[????]";
            // 
            // lblRenewedLicenseID
            // 
            lblRenewedLicenseID.AutoSize = true;
            lblRenewedLicenseID.Location = new Point(634, 30);
            lblRenewedLicenseID.Name = "lblRenewedLicenseID";
            lblRenewedLicenseID.Size = new Size(53, 20);
            lblRenewedLicenseID.TabIndex = 12;
            lblRenewedLicenseID.Text = "[????]";
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.Location = new Point(186, 30);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(53, 20);
            lblApplicationID.TabIndex = 11;
            lblApplicationID.Text = "[????]";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label12.Location = new Point(437, 136);
            label12.Name = "label12";
            label12.Size = new Size(99, 20);
            label12.TabIndex = 10;
            label12.Text = "Total Fees:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label11.Location = new Point(9, 161);
            label11.Name = "label11";
            label11.Size = new Size(61, 20);
            label11.TabIndex = 9;
            label11.Text = "Notes:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label10.Location = new Point(9, 136);
            label10.Name = "label10";
            label10.Size = new Size(121, 20);
            label10.TabIndex = 8;
            label10.Text = "License Fees:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label9.Location = new Point(433, 109);
            label9.Name = "label9";
            label9.Size = new Size(103, 20);
            label9.TabIndex = 7;
            label9.Text = "Created By:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label8.Location = new Point(433, 83);
            label8.Name = "label8";
            label8.Size = new Size(138, 20);
            label8.TabIndex = 6;
            label8.Text = "Expiration Date:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label7.Location = new Point(433, 55);
            label7.Name = "label7";
            label7.Size = new Size(132, 20);
            label7.TabIndex = 5;
            label7.Text = "Old License ID:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label6.Location = new Point(433, 30);
            label6.Name = "label6";
            label6.Size = new Size(180, 20);
            label6.TabIndex = 4;
            label6.Text = "Renewed License ID:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label5.Location = new Point(9, 109);
            label5.Name = "label5";
            label5.Size = new Size(148, 20);
            label5.TabIndex = 3;
            label5.Text = "Application Fees:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label4.Location = new Point(9, 83);
            label4.Name = "label4";
            label4.Size = new Size(102, 20);
            label4.TabIndex = 2;
            label4.Text = "Issue Date:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label3.Location = new Point(9, 55);
            label3.Name = "label3";
            label3.Size = new Size(147, 20);
            label3.TabIndex = 1;
            label3.Text = "Application Date:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(9, 30);
            label2.Name = "label2";
            label2.Size = new Size(160, 20);
            label2.TabIndex = 0;
            label2.Text = "R.L.Application ID:";
            // 
            // llShowLicenseHistory
            // 
            llShowLicenseHistory.AutoSize = true;
            llShowLicenseHistory.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Underline);
            llShowLicenseHistory.ForeColor = Color.Blue;
            llShowLicenseHistory.Location = new Point(12, 602);
            llShowLicenseHistory.Name = "llShowLicenseHistory";
            llShowLicenseHistory.Size = new Size(169, 20);
            llShowLicenseHistory.TabIndex = 22;
            llShowLicenseHistory.Text = "Show Licenses History";
            // 
            // llShowLicenseInfo
            // 
            llShowLicenseInfo.AutoSize = true;
            llShowLicenseInfo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Underline);
            llShowLicenseInfo.ForeColor = Color.Blue;
            llShowLicenseInfo.Location = new Point(221, 602);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(183, 20);
            llShowLicenseInfo.TabIndex = 23;
            llShowLicenseInfo.Text = "Show New Licenses Info";
            // 
            // btClose
            // 
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI", 10F);
            btClose.Image = (Image)resources.GetObject("btClose.Image");
            btClose.ImageAlign = ContentAlignment.MiddleLeft;
            btClose.Location = new Point(605, 596);
            btClose.Name = "btClose";
            btClose.Size = new Size(117, 32);
            btClose.TabIndex = 24;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            // 
            // btRenewLicense
            // 
            btRenewLicense.FlatStyle = FlatStyle.Flat;
            btRenewLicense.Font = new Font("Segoe UI", 10F);
            btRenewLicense.Image = (Image)resources.GetObject("btRenewLicense.Image");
            btRenewLicense.ImageAlign = ContentAlignment.MiddleLeft;
            btRenewLicense.Location = new Point(742, 596);
            btRenewLicense.Name = "btRenewLicense";
            btRenewLicense.Size = new Size(117, 32);
            btRenewLicense.TabIndex = 25;
            btRenewLicense.Text = " Renew";
            btRenewLicense.UseVisualStyleBackColor = true;
            btRenewLicense.Click += btRenewLicense_Click_1;
            // 
            // fmRenewLocalDrivingLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(883, 636);
            Controls.Add(btRenewLicense);
            Controls.Add(btClose);
            Controls.Add(llShowLicenseHistory);
            Controls.Add(llShowLicenseInfo);
            Controls.Add(gpApplicationInfo);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmRenewLocalDrivingLicenseApplication";
            Text = "Renew Local Driving License";
            gpApplicationInfo.ResumeLayout(false);
            gpApplicationInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private License.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private GroupBox gpApplicationInfo;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label12;
        private TextBox txtNotes;
        private Label lblTotalFees;
        private Label lblLicenseFees;
        private Label lblApplicationFees;
        private Label lblExpirationDate;
        private Label lblIssueDate;
        private Label lblApplicationDate;
        private Label lblCreatedByUser;
        private Label lblOldLicenseID;
        private Label lblRenewedLicenseID;
        private Label lblApplicationID;
        private Label llShowLicenseHistory;
        private Label llShowLicenseInfo;
        private Button btClose;
        private Button btRenewLicense;
    }
}