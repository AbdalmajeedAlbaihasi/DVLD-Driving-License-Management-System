namespace DVLD_Desktop_Net8.Applications.International_License
{
    partial class fmNewInternationalLicenseApplication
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmNewInternationalLicenseApplication));
            lblTitle = new Label();
            ctrlDriverLicenseInfoWithFilter1 = new DVLD_Desktop_Net8.License.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            btIssueLicense = new Button();
            btClose = new Button();
            llShowLicenseHistory = new Label();
            llShowLicenseInfo = new Label();
            gpApplicationInfo = new GroupBox();
            lblFees = new Label();
            lblExpirationDate = new Label();
            lblIssueDate = new Label();
            lblApplicationDate = new Label();
            lblCreatedByUser = new Label();
            lblLocalLicenseID = new Label();
            lblInternationalLicenseID = new Label();
            lblApplicationID = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            gpApplicationInfo.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(211, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(511, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "International License Application";
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.BackColor = Color.White;
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(12, 49);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(862, 333);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 1;
            ctrlDriverLicenseInfoWithFilter1.Load += ctrlDriverLicenseInfoWithFilter1_Load;
            // 
            // btIssueLicense
            // 
            btIssueLicense.FlatStyle = FlatStyle.Flat;
            btIssueLicense.Font = new Font("Segoe UI", 10F);
            btIssueLicense.Image = (Image)resources.GetObject("btIssueLicense.Image");
            btIssueLicense.ImageAlign = ContentAlignment.MiddleLeft;
            btIssueLicense.Location = new Point(751, 556);
            btIssueLicense.Name = "btIssueLicense";
            btIssueLicense.Size = new Size(117, 32);
            btIssueLicense.TabIndex = 30;
            btIssueLicense.Text = "Issue";
            btIssueLicense.UseVisualStyleBackColor = true;
            // 
            // btClose
            // 
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI", 10F);
            btClose.Image = (Image)resources.GetObject("btClose.Image");
            btClose.ImageAlign = ContentAlignment.MiddleLeft;
            btClose.Location = new Point(614, 556);
            btClose.Name = "btClose";
            btClose.Size = new Size(117, 32);
            btClose.TabIndex = 29;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            // 
            // llShowLicenseHistory
            // 
            llShowLicenseHistory.AutoSize = true;
            llShowLicenseHistory.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Underline);
            llShowLicenseHistory.ForeColor = Color.Blue;
            llShowLicenseHistory.Location = new Point(21, 562);
            llShowLicenseHistory.Name = "llShowLicenseHistory";
            llShowLicenseHistory.Size = new Size(169, 20);
            llShowLicenseHistory.TabIndex = 27;
            llShowLicenseHistory.Text = "Show Licenses History";
            // 
            // llShowLicenseInfo
            // 
            llShowLicenseInfo.AutoSize = true;
            llShowLicenseInfo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Underline);
            llShowLicenseInfo.ForeColor = Color.Blue;
            llShowLicenseInfo.Location = new Point(230, 562);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(148, 20);
            llShowLicenseInfo.TabIndex = 28;
            llShowLicenseInfo.Text = "Show Licenses Info";
            // 
            // gpApplicationInfo
            // 
            gpApplicationInfo.Controls.Add(lblFees);
            gpApplicationInfo.Controls.Add(lblExpirationDate);
            gpApplicationInfo.Controls.Add(lblIssueDate);
            gpApplicationInfo.Controls.Add(lblApplicationDate);
            gpApplicationInfo.Controls.Add(lblCreatedByUser);
            gpApplicationInfo.Controls.Add(lblLocalLicenseID);
            gpApplicationInfo.Controls.Add(lblInternationalLicenseID);
            gpApplicationInfo.Controls.Add(lblApplicationID);
            gpApplicationInfo.Controls.Add(label9);
            gpApplicationInfo.Controls.Add(label8);
            gpApplicationInfo.Controls.Add(label7);
            gpApplicationInfo.Controls.Add(label6);
            gpApplicationInfo.Controls.Add(label5);
            gpApplicationInfo.Controls.Add(label4);
            gpApplicationInfo.Controls.Add(label3);
            gpApplicationInfo.Controls.Add(label2);
            gpApplicationInfo.Font = new Font("Microsoft Sans Serif", 12F);
            gpApplicationInfo.Location = new Point(12, 388);
            gpApplicationInfo.Name = "gpApplicationInfo";
            gpApplicationInfo.Size = new Size(856, 160);
            gpApplicationInfo.TabIndex = 26;
            gpApplicationInfo.TabStop = false;
            gpApplicationInfo.Text = "Application Info";
            // 
            // lblFees
            // 
            lblFees.AutoSize = true;
            lblFees.Location = new Point(172, 122);
            lblFees.Name = "lblFees";
            lblFees.Size = new Size(44, 20);
            lblFees.TabIndex = 18;
            lblFees.Text = "[$$$]";
            // 
            // lblExpirationDate
            // 
            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(587, 94);
            lblExpirationDate.Name = "lblExpirationDate";
            lblExpirationDate.Size = new Size(97, 20);
            lblExpirationDate.TabIndex = 17;
            lblExpirationDate.Text = "[??/??/????]";
            // 
            // lblIssueDate
            // 
            lblIssueDate.AutoSize = true;
            lblIssueDate.Location = new Point(172, 94);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(97, 20);
            lblIssueDate.TabIndex = 16;
            lblIssueDate.Text = "[??/??/????]";
            // 
            // lblApplicationDate
            // 
            lblApplicationDate.AutoSize = true;
            lblApplicationDate.Location = new Point(172, 64);
            lblApplicationDate.Name = "lblApplicationDate";
            lblApplicationDate.Size = new Size(97, 20);
            lblApplicationDate.TabIndex = 15;
            lblApplicationDate.Text = "[??/??/????]";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(587, 122);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(53, 20);
            lblCreatedByUser.TabIndex = 14;
            lblCreatedByUser.Text = "[????]";
            // 
            // lblLocalLicenseID
            // 
            lblLocalLicenseID.AutoSize = true;
            lblLocalLicenseID.Location = new Point(587, 64);
            lblLocalLicenseID.Name = "lblLocalLicenseID";
            lblLocalLicenseID.Size = new Size(53, 20);
            lblLocalLicenseID.TabIndex = 13;
            lblLocalLicenseID.Text = "[????]";
            // 
            // lblInternationalLicenseID
            // 
            lblInternationalLicenseID.AutoSize = true;
            lblInternationalLicenseID.Location = new Point(587, 35);
            lblInternationalLicenseID.Name = "lblInternationalLicenseID";
            lblInternationalLicenseID.Size = new Size(53, 20);
            lblInternationalLicenseID.TabIndex = 12;
            lblInternationalLicenseID.Text = "[????]";
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.Location = new Point(172, 35);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(53, 20);
            lblApplicationID.TabIndex = 11;
            lblApplicationID.Text = "[????]";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label9.Location = new Point(433, 122);
            label9.Name = "label9";
            label9.Size = new Size(103, 20);
            label9.TabIndex = 7;
            label9.Text = "Created By:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label8.Location = new Point(433, 94);
            label8.Name = "label8";
            label8.Size = new Size(138, 20);
            label8.TabIndex = 6;
            label8.Text = "Expiration Date:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label7.Location = new Point(433, 64);
            label7.Name = "label7";
            label7.Size = new Size(148, 20);
            label7.TabIndex = 5;
            label7.Text = "Local License ID:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label6.Location = new Point(433, 35);
            label6.Name = "label6";
            label6.Size = new Size(126, 20);
            label6.TabIndex = 4;
            label6.Text = "I.L License ID:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label5.Location = new Point(9, 122);
            label5.Name = "label5";
            label5.Size = new Size(54, 20);
            label5.TabIndex = 3;
            label5.Text = "Fees:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label4.Location = new Point(9, 94);
            label4.Name = "label4";
            label4.Size = new Size(102, 20);
            label4.TabIndex = 2;
            label4.Text = "Issue Date:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label3.Location = new Point(9, 64);
            label3.Name = "label3";
            label3.Size = new Size(147, 20);
            label3.TabIndex = 1;
            label3.Text = "Application Date:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(9, 35);
            label2.Name = "label2";
            label2.Size = new Size(153, 20);
            label2.TabIndex = 0;
            label2.Text = "I.L.Application ID:";
            // 
            // fmNewInternationalLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(880, 599);
            Controls.Add(btIssueLicense);
            Controls.Add(btClose);
            Controls.Add(llShowLicenseHistory);
            Controls.Add(llShowLicenseInfo);
            Controls.Add(gpApplicationInfo);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmNewInternationalLicenseApplication";
            StartPosition = FormStartPosition.CenterParent;
            Text = "New International License Application";
            gpApplicationInfo.ResumeLayout(false);
            gpApplicationInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private License.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private Button btIssueLicense;
        private Button btClose;
        private Label llShowLicenseHistory;
        private Label llShowLicenseInfo;
        private GroupBox gpApplicationInfo;
        private Label lblFees;
        private Label lblExpirationDate;
        private Label lblIssueDate;
        private Label lblApplicationDate;
        private Label lblCreatedByUser;
        private Label lblLocalLicenseID;
        private Label lblInternationalLicenseID;
        private Label lblApplicationID;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}