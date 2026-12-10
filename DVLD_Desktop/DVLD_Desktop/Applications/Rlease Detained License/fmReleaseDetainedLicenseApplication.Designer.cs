namespace DVLD_Desktop_Net8.Applications.Rlease_Detained_License
{
    partial class fmReleaseDetainedLicenseApplication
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmReleaseDetainedLicenseApplication));
            btRelease = new Button();
            llShowLicenseHistory = new Label();
            llShowLicenseInfo = new Label();
            lblTotalFees = new Label();
            lblApplicationFees = new Label();
            lblDetainDate = new Label();
            lblApplicationID = new Label();
            lblCreatedByUser = new Label();
            lblLicenseID = new Label();
            lblDetainID = new Label();
            label12 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            btClose = new Button();
            gpDetain = new GroupBox();
            lblFineFees = new Label();
            ctrlDriverLicenseInfoWithFilter1 = new DVLD_Desktop_Net8.License.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            label1 = new Label();
            errorProvider1 = new ErrorProvider(components);
            gpDetain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // btRelease
            // 
            btRelease.FlatStyle = FlatStyle.Flat;
            btRelease.Font = new Font("Segoe UI", 10F);
            btRelease.Image = (Image)resources.GetObject("btRelease.Image");
            btRelease.ImageAlign = ContentAlignment.MiddleLeft;
            btRelease.Location = new Point(737, 521);
            btRelease.Name = "btRelease";
            btRelease.Size = new Size(131, 32);
            btRelease.TabIndex = 32;
            btRelease.Text = "Release";
            btRelease.UseVisualStyleBackColor = true;
            // 
            // llShowLicenseHistory
            // 
            llShowLicenseHistory.AutoSize = true;
            llShowLicenseHistory.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Underline);
            llShowLicenseHistory.ForeColor = Color.Blue;
            llShowLicenseHistory.Location = new Point(21, 527);
            llShowLicenseHistory.Name = "llShowLicenseHistory";
            llShowLicenseHistory.Size = new Size(169, 20);
            llShowLicenseHistory.TabIndex = 29;
            llShowLicenseHistory.Text = "Show Licenses History";
            // 
            // llShowLicenseInfo
            // 
            llShowLicenseInfo.AutoSize = true;
            llShowLicenseInfo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Underline);
            llShowLicenseInfo.ForeColor = Color.Blue;
            llShowLicenseInfo.Location = new Point(230, 527);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(148, 20);
            llShowLicenseInfo.TabIndex = 30;
            llShowLicenseInfo.Text = "Show Licenses Info";
            // 
            // lblTotalFees
            // 
            lblTotalFees.AutoSize = true;
            lblTotalFees.Location = new Point(166, 103);
            lblTotalFees.Name = "lblTotalFees";
            lblTotalFees.Size = new Size(44, 20);
            lblTotalFees.TabIndex = 20;
            lblTotalFees.Text = "[$$$]";
            // 
            // lblApplicationFees
            // 
            lblApplicationFees.AutoSize = true;
            lblApplicationFees.Location = new Point(166, 77);
            lblApplicationFees.Name = "lblApplicationFees";
            lblApplicationFees.Size = new Size(44, 20);
            lblApplicationFees.TabIndex = 18;
            lblApplicationFees.Text = "[$$$]";
            // 
            // lblDetainDate
            // 
            lblDetainDate.AutoSize = true;
            lblDetainDate.Location = new Point(166, 52);
            lblDetainDate.Name = "lblDetainDate";
            lblDetainDate.Size = new Size(97, 20);
            lblDetainDate.TabIndex = 15;
            lblDetainDate.Text = "[??/??/????]";
            // 
            // lblApplicationID
            // 
            lblApplicationID.AutoSize = true;
            lblApplicationID.Location = new Point(581, 103);
            lblApplicationID.Name = "lblApplicationID";
            lblApplicationID.Size = new Size(53, 20);
            lblApplicationID.TabIndex = 14;
            lblApplicationID.Text = "[????]";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(581, 52);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(53, 20);
            lblCreatedByUser.TabIndex = 13;
            lblCreatedByUser.Text = "[????]";
            lblCreatedByUser.Click += label15_Click;
            // 
            // lblLicenseID
            // 
            lblLicenseID.AutoSize = true;
            lblLicenseID.Location = new Point(581, 28);
            lblLicenseID.Name = "lblLicenseID";
            lblLicenseID.Size = new Size(53, 20);
            lblLicenseID.TabIndex = 12;
            lblLicenseID.Text = "[????]";
            // 
            // lblDetainID
            // 
            lblDetainID.AutoSize = true;
            lblDetainID.Location = new Point(166, 28);
            lblDetainID.Name = "lblDetainID";
            lblDetainID.Size = new Size(53, 20);
            lblDetainID.TabIndex = 11;
            lblDetainID.Text = "[????]";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label12.Location = new Point(9, 103);
            label12.Name = "label12";
            label12.Size = new Size(99, 20);
            label12.TabIndex = 10;
            label12.Text = "Total Fees:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label9.Location = new Point(433, 103);
            label9.Name = "label9";
            label9.Size = new Size(127, 20);
            label9.TabIndex = 7;
            label9.Text = "Application ID:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label8.Location = new Point(433, 77);
            label8.Name = "label8";
            label8.Size = new Size(94, 20);
            label8.TabIndex = 6;
            label8.Text = "Fine Fees:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label7.Location = new Point(433, 52);
            label7.Name = "label7";
            label7.Size = new Size(103, 20);
            label7.TabIndex = 5;
            label7.Text = "Created By:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label6.Location = new Point(433, 28);
            label6.Name = "label6";
            label6.Size = new Size(100, 20);
            label6.TabIndex = 4;
            label6.Text = "License ID:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label5.Location = new Point(9, 77);
            label5.Name = "label5";
            label5.Size = new Size(148, 20);
            label5.TabIndex = 3;
            label5.Text = "Application Fees:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label3.Location = new Point(9, 52);
            label3.Name = "label3";
            label3.Size = new Size(111, 20);
            label3.TabIndex = 1;
            label3.Text = "Detain Date:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(9, 28);
            label2.Name = "label2";
            label2.Size = new Size(91, 20);
            label2.TabIndex = 0;
            label2.Text = "Detain ID:";
            // 
            // btClose
            // 
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI", 10F);
            btClose.Image = (Image)resources.GetObject("btClose.Image");
            btClose.ImageAlign = ContentAlignment.MiddleLeft;
            btClose.Location = new Point(605, 521);
            btClose.Name = "btClose";
            btClose.Size = new Size(117, 32);
            btClose.TabIndex = 31;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            // 
            // gpDetain
            // 
            gpDetain.Controls.Add(lblFineFees);
            gpDetain.Controls.Add(lblTotalFees);
            gpDetain.Controls.Add(lblApplicationFees);
            gpDetain.Controls.Add(lblDetainDate);
            gpDetain.Controls.Add(lblApplicationID);
            gpDetain.Controls.Add(lblCreatedByUser);
            gpDetain.Controls.Add(lblLicenseID);
            gpDetain.Controls.Add(lblDetainID);
            gpDetain.Controls.Add(label12);
            gpDetain.Controls.Add(label9);
            gpDetain.Controls.Add(label8);
            gpDetain.Controls.Add(label7);
            gpDetain.Controls.Add(label6);
            gpDetain.Controls.Add(label5);
            gpDetain.Controls.Add(label3);
            gpDetain.Controls.Add(label2);
            gpDetain.Font = new Font("Microsoft Sans Serif", 12F);
            gpDetain.Location = new Point(12, 378);
            gpDetain.Name = "gpDetain";
            gpDetain.Size = new Size(856, 137);
            gpDetain.TabIndex = 28;
            gpDetain.TabStop = false;
            gpDetain.Text = "Application New License Info";
            // 
            // lblFineFees
            // 
            lblFineFees.AutoSize = true;
            lblFineFees.Location = new Point(581, 77);
            lblFineFees.Name = "lblFineFees";
            lblFineFees.Size = new Size(44, 20);
            lblFineFees.TabIndex = 21;
            lblFineFees.Text = "[$$$]";
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.BackColor = Color.White;
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(12, 37);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(877, 335);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 27;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(252, 6);
            label1.Name = "label1";
            label1.Size = new Size(409, 37);
            label1.TabIndex = 26;
            label1.Text = "Release Detained License";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // fmReleaseDetainedLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(885, 567);
            Controls.Add(btRelease);
            Controls.Add(llShowLicenseHistory);
            Controls.Add(llShowLicenseInfo);
            Controls.Add(btClose);
            Controls.Add(gpDetain);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmReleaseDetainedLicenseApplication";
            Text = "Release Detained License";
            gpDetain.ResumeLayout(false);
            gpDetain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnReleaseDetainedLicense;
        private Button btRelease;
        private Label llShowLicenseHistory;
        private Label llShowLicenseInfo;
        private Label lblTotalFees;
        private Label lblApplicationFees;
        private Label lblDetainDate;
        private Label lblApplicationID;
        private Label lblCreatedByUser;
        private Label lblLicenseID;
        private Label lblDetainID;
        private Label label12;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label3;
        private Label label2;
        private Button btClose;
        private GroupBox gpDetain;
        private License.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private Label label1;
        private Label lblFineFees;
        private ErrorProvider errorProvider1;
    }
}