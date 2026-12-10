namespace DVLD_Desktop_Net8.License.Detain_License
{
    partial class fmDetainLicenseApplication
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmDetainLicenseApplication));
            label1 = new Label();
            gpApplicationInfo = new GroupBox();
            txtFineFees = new TextBox();
            lblDetainDate = new Label();
            lblCreatedByUser = new Label();
            lblLicenseID = new Label();
            lblDetainID = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label3 = new Label();
            label2 = new Label();
            btClose = new Button();
            llShowLicenseHistory = new Label();
            llShowLicenseInfo = new Label();
            ctrlDriverLicenseInfoWithFilter1 = new DVLD_Desktop_Net8.License.Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter();
            btDetain = new Button();
            errorProvider1 = new ErrorProvider(components);
            gpApplicationInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(335, 9);
            label1.Name = "label1";
            label1.Size = new Size(241, 37);
            label1.TabIndex = 33;
            label1.Text = "Detain License";
            // 
            // gpApplicationInfo
            // 
            gpApplicationInfo.Controls.Add(txtFineFees);
            gpApplicationInfo.Controls.Add(lblDetainDate);
            gpApplicationInfo.Controls.Add(lblCreatedByUser);
            gpApplicationInfo.Controls.Add(lblLicenseID);
            gpApplicationInfo.Controls.Add(lblDetainID);
            gpApplicationInfo.Controls.Add(label8);
            gpApplicationInfo.Controls.Add(label7);
            gpApplicationInfo.Controls.Add(label6);
            gpApplicationInfo.Controls.Add(label3);
            gpApplicationInfo.Controls.Add(label2);
            gpApplicationInfo.Font = new Font("Microsoft Sans Serif", 12F);
            gpApplicationInfo.Location = new Point(3, 367);
            gpApplicationInfo.Name = "gpApplicationInfo";
            gpApplicationInfo.Size = new Size(856, 111);
            gpApplicationInfo.TabIndex = 35;
            gpApplicationInfo.TabStop = false;
            gpApplicationInfo.Text = "Application New License Info";
            // 
            // txtFineFees
            // 
            txtFineFees.Location = new Point(145, 78);
            txtFineFees.Multiline = true;
            txtFineFees.Name = "txtFineFees";
            txtFineFees.Size = new Size(97, 20);
            txtFineFees.TabIndex = 16;
            // 
            // lblDetainDate
            // 
            lblDetainDate.AutoSize = true;
            lblDetainDate.Location = new Point(145, 53);
            lblDetainDate.Name = "lblDetainDate";
            lblDetainDate.Size = new Size(97, 20);
            lblDetainDate.TabIndex = 15;
            lblDetainDate.Text = "[??/??/????]";
            // 
            // lblCreatedByUser
            // 
            lblCreatedByUser.AutoSize = true;
            lblCreatedByUser.Location = new Point(577, 53);
            lblCreatedByUser.Name = "lblCreatedByUser";
            lblCreatedByUser.Size = new Size(53, 20);
            lblCreatedByUser.TabIndex = 13;
            lblCreatedByUser.Text = "[????]";
            // 
            // lblLicenseID
            // 
            lblLicenseID.AutoSize = true;
            lblLicenseID.Location = new Point(577, 28);
            lblLicenseID.Name = "lblLicenseID";
            lblLicenseID.Size = new Size(53, 20);
            lblLicenseID.TabIndex = 12;
            lblLicenseID.Text = "[????]";
            // 
            // lblDetainID
            // 
            lblDetainID.AutoSize = true;
            lblDetainID.Location = new Point(145, 28);
            lblDetainID.Name = "lblDetainID";
            lblDetainID.Size = new Size(53, 20);
            lblDetainID.TabIndex = 11;
            lblDetainID.Text = "[????]";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label8.Location = new Point(9, 78);
            label8.Name = "label8";
            label8.Size = new Size(94, 20);
            label8.TabIndex = 6;
            label8.Text = "Fine Fees:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label7.Location = new Point(433, 53);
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
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label3.Location = new Point(9, 53);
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
            btClose.Location = new Point(596, 484);
            btClose.Name = "btClose";
            btClose.Size = new Size(117, 32);
            btClose.TabIndex = 38;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            // 
            // llShowLicenseHistory
            // 
            llShowLicenseHistory.AutoSize = true;
            llShowLicenseHistory.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Underline);
            llShowLicenseHistory.ForeColor = Color.Blue;
            llShowLicenseHistory.Location = new Point(12, 490);
            llShowLicenseHistory.Name = "llShowLicenseHistory";
            llShowLicenseHistory.Size = new Size(169, 20);
            llShowLicenseHistory.TabIndex = 36;
            llShowLicenseHistory.Text = "Show Licenses History";
            // 
            // llShowLicenseInfo
            // 
            llShowLicenseInfo.AutoSize = true;
            llShowLicenseInfo.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Underline);
            llShowLicenseInfo.ForeColor = Color.Blue;
            llShowLicenseInfo.Location = new Point(221, 490);
            llShowLicenseInfo.Name = "llShowLicenseInfo";
            llShowLicenseInfo.Size = new Size(148, 20);
            llShowLicenseInfo.TabIndex = 37;
            llShowLicenseInfo.Text = "Show Licenses Info";
            // 
            // ctrlDriverLicenseInfoWithFilter1
            // 
            ctrlDriverLicenseInfoWithFilter1.BackColor = Color.White;
            ctrlDriverLicenseInfoWithFilter1.Location = new Point(3, 34);
            ctrlDriverLicenseInfoWithFilter1.Name = "ctrlDriverLicenseInfoWithFilter1";
            ctrlDriverLicenseInfoWithFilter1.Size = new Size(877, 334);
            ctrlDriverLicenseInfoWithFilter1.TabIndex = 34;
            // 
            // btDetain
            // 
            btDetain.FlatStyle = FlatStyle.Flat;
            btDetain.Font = new Font("Segoe UI", 10F);
            btDetain.Image = (Image)resources.GetObject("btDetain.Image");
            btDetain.ImageAlign = ContentAlignment.MiddleLeft;
            btDetain.Location = new Point(728, 484);
            btDetain.Name = "btDetain";
            btDetain.Size = new Size(131, 32);
            btDetain.TabIndex = 39;
            btDetain.Text = "Detain";
            btDetain.UseVisualStyleBackColor = true;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // fmDetainLicenseApplication
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(874, 528);
            Controls.Add(label1);
            Controls.Add(gpApplicationInfo);
            Controls.Add(btClose);
            Controls.Add(llShowLicenseHistory);
            Controls.Add(llShowLicenseInfo);
            Controls.Add(ctrlDriverLicenseInfoWithFilter1);
            Controls.Add(btDetain);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmDetainLicenseApplication";
            Text = "Detain License Application";
            gpApplicationInfo.ResumeLayout(false);
            gpApplicationInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox gpApplicationInfo;
        private TextBox txtFineFees;
        private Label lblDetainDate;
        private Label lblCreatedByUser;
        private Label lblLicenseID;
        private Label lblDetainID;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label3;
        private Label label2;
        private Button btClose;
        private Label llShowLicenseHistory;
        private Label llShowLicenseInfo;
        private Local_Licenses.Controls.ctrlDriverLicenseInfoWithFilter ctrlDriverLicenseInfoWithFilter1;
        private Button btDetain;
        private ErrorProvider errorProvider1;
    }
}