namespace DVLD_Desktop_Net8.Applications.ReplaceLostOrDamagedLicense
{
    partial class fmReplaceLostOrDamagedLicenseApplication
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmReplaceLostOrDamagedLicenseApplication));
            ctrlDriverLicenseInfoWithFilter1 = new DVLD_Desktop_Net8.License.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            gbReplacementFor = new GroupBox();
            rbLostLicense = new RadioButton();
            rbDamagedLicense = new RadioButton();
            btIssueReplacement = new Button();
            btClose = new Button();
            llShowLicenseHistory = new Label();
            llShowLicenseInfo = new Label();
            gpApplicationInfo = new GroupBox();
            lblApplicationFees = new Label();
            lblApplicationDate = new Label();
            lblCreatedByUser = new Label();
            lblOldLicenseID = new Label();
            lblRreplacedLicenseID = new Label();
            lblApplicationID = new Label();
            label9 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            gbReplacementFor.SuspendLayout();
            gpApplicationInfo.SuspendLayout();
            SuspendLayout();
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.BackColor = Color.White;
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(2, 2);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(877, 337);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 0;
            // 
            // gbReplacementFor
            // 
            gbReplacementFor.Controls.Add(rbLostLicense);
            gbReplacementFor.Controls.Add(rbDamagedLicense);
            gbReplacementFor.Font = new Font("Microsoft Sans Serif", 12F);
            gbReplacementFor.Location = new Point(564, 5);
            gbReplacementFor.Name = "gbReplacementFor";
            gbReplacementFor.Size = new Size(292, 66);
            gbReplacementFor.TabIndex = 1;
            gbReplacementFor.TabStop = false;
            gbReplacementFor.Text = "Repalcement For:";
            // 
            // rbLostLicense
            // 
            rbLostLicense.AutoSize = true;
            rbLostLicense.Location = new Point(169, 25);
            rbLostLicense.Name = "rbLostLicense";
            rbLostLicense.Size = new Size(117, 24);
            rbLostLicense.TabIndex = 1;
            rbLostLicense.TabStop = true;
            rbLostLicense.Text = "Lost License";
            rbLostLicense.UseVisualStyleBackColor = true;
            // 
            // rbDamagedLicense
            // 
            rbDamagedLicense.AutoSize = true;
            rbDamagedLicense.Location = new Point(6, 25);
            rbDamagedLicense.Name = "rbDamagedLicense";
            rbDamagedLicense.Size = new Size(156, 24);
            rbDamagedLicense.TabIndex = 0;
            rbDamagedLicense.TabStop = true;
            rbDamagedLicense.Text = "Damaged License";
            rbDamagedLicense.UseVisualStyleBackColor = true;
            // 
            // btIssueReplacement
            // 
            btIssueReplacement.FlatStyle = FlatStyle.Flat;
            btIssueReplacement.Font = new Font("Segoe UI", 10F);
            btIssueReplacement.Image = (Image)resources.GetObject("btIssueReplacement.Image");
            btIssueReplacement.ImageAlign = ContentAlignment.MiddleLeft;
            btIssueReplacement.Location = new Point(642, 458);
            btIssueReplacement.Name = "btIssueReplacement";
            btIssueReplacement.Size = new Size(222, 32);
            btIssueReplacement.TabIndex = 30;
            btIssueReplacement.Text = "Issue Replacement";
            btIssueReplacement.UseVisualStyleBackColor = true;
            // 
            // btClose
            // 
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI", 10F);
            btClose.Image = (Image)resources.GetObject("btClose.Image");
            btClose.ImageAlign = ContentAlignment.MiddleLeft;
            btClose.Location = new Point(517, 458);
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
            llShowLicenseHistory.Location = new Point(17, 464);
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
            llShowLicenseInfo.Location = new Point(226, 464);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(183, 20);
            llShowLicenseInfo.TabIndex = 28;
            llShowLicenseInfo.Text = "Show New Licenses Info";
            // 
            // gpApplicationInfo
            // 
            gpApplicationInfo.Controls.Add(lblApplicationFees);
            gpApplicationInfo.Controls.Add(lblApplicationDate);
            gpApplicationInfo.Controls.Add(lblCreatedByUser);
            gpApplicationInfo.Controls.Add(lblOldLicenseID);
            gpApplicationInfo.Controls.Add(lblRreplacedLicenseID);
            gpApplicationInfo.Controls.Add(lblApplicationID);
            gpApplicationInfo.Controls.Add(label9);
            gpApplicationInfo.Controls.Add(label7);
            gpApplicationInfo.Controls.Add(label6);
            gpApplicationInfo.Controls.Add(label5);
            gpApplicationInfo.Controls.Add(label3);
            gpApplicationInfo.Controls.Add(label2);
            gpApplicationInfo.Font = new Font("Microsoft Sans Serif", 12F);
            gpApplicationInfo.Location = new Point(2, 334);
            gpApplicationInfo.Name = "gpApplicationInfo";
            gpApplicationInfo.Size = new Size(854, 118);
            gpApplicationInfo.TabIndex = 26;
            gpApplicationInfo.TabStop = false;
            gpApplicationInfo.Text = "Application New License Info";
            // 
            // lblApplicationFees
            // 
            lblApplicationFees.AutoSize = true;
            lblApplicationFees.Location = new Point(186, 81);
            lblApplicationFees.Name = "lblApplicationFees";
            lblApplicationFees.Size = new Size(44, 20);
            lblApplicationFees.TabIndex = 18;
            lblApplicationFees.Text = "[$$$]";
            // 
            // lblApplicationDate
            // 
            lblApplicationDate.AutoSize = true;
            lblApplicationDate.Location = new Point(186, 53);
            lblApplicationDate.Name = "lblApplicationDate";
            lblApplicationDate.Size = new Size(97, 20);
            lblApplicationDate.TabIndex = 15;
            lblApplicationDate.Text = "[??/??/????]";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(634, 81);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(53, 20);
            lblCreatedByUser.TabIndex = 14;
            lblCreatedByUser.Text = "[????]";
            // 
            // lblOldLicenseID
            // 
            lblOldLicenseID.AutoSize = true;
            lblOldLicenseID.Location = new Point(634, 53);
            lblOldLicenseID.Name = "lblOldLicenseID";
            lblOldLicenseID.Size = new Size(53, 20);
            lblOldLicenseID.TabIndex = 13;
            lblOldLicenseID.Text = "[????]";
            // 
            // lblRreplacedLicenseID
            // 
            lblRreplacedLicenseID.AutoSize = true;
            lblRreplacedLicenseID.Location = new Point(634, 27);
            lblRreplacedLicenseID.Name = "lblRreplacedLicenseID";
            lblRreplacedLicenseID.Size = new Size(53, 20);
            lblRreplacedLicenseID.TabIndex = 12;
            lblRreplacedLicenseID.Text = "[????]";
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.Location = new Point(186, 27);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(53, 20);
            lblApplicationID.TabIndex = 11;
            lblApplicationID.Text = "[????]";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label9.Location = new Point(433, 81);
            label9.Name = "label9";
            label9.Size = new Size(103, 20);
            label9.TabIndex = 7;
            label9.Text = "Created By:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label7.Location = new Point(433, 53);
            label7.Name = "label7";
            label7.Size = new Size(132, 20);
            label7.TabIndex = 5;
            label7.Text = "Old License ID:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label6.Location = new Point(433, 27);
            label6.Name = "label6";
            label6.Size = new Size(181, 20);
            label6.TabIndex = 4;
            label6.Text = "Replaced License ID:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label5.Location = new Point(10, 81);
            label5.Name = "label5";
            label5.Size = new Size(148, 20);
            label5.TabIndex = 3;
            label5.Text = "Application Fees:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label3.Location = new Point(10, 53);
            label3.Name = "label3";
            label3.Size = new Size(147, 20);
            label3.TabIndex = 1;
            label3.Text = "Application Date:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(10, 27);
            label2.Name = "label2";
            label2.Size = new Size(160, 20);
            label2.TabIndex = 0;
            label2.Text = "L.R.Application ID:";
            // 
            // fmReplaceLostOrDamagedLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(871, 501);
            Controls.Add(btIssueReplacement);
            Controls.Add(btClose);
            Controls.Add(llShowLicenseHistory);
            Controls.Add(llShowLicenseInfo);
            Controls.Add(gpApplicationInfo);
            Controls.Add(gbReplacementFor);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmReplaceLostOrDamagedLicenseApplication";
            Text = "License Replacement";
            gbReplacementFor.ResumeLayout(false);
            gbReplacementFor.PerformLayout();
            gpApplicationInfo.ResumeLayout(false);
            gpApplicationInfo.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private License.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private GroupBox gbReplacementFor;
        private RadioButton rbLostLicense;
        private RadioButton rbDamagedLicense;
        private Button btIssueReplacement;
        private Button btClose;
        private Label llShowLicenseHistory;
        private Label llShowLicenseInfo;
        private GroupBox gpApplicationInfo;
        private Label lblApplicationFees;
        private Label lblApplicationDate;
        private Label lblCreatedByUser;
        private Label lblOldLicenseID;
        private Label lblRreplacedLicenseID;
        private Label lblApplicationID;
        private Label label9;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label2;
    }
}