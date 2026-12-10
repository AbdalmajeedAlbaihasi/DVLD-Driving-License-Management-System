namespace DVLD_Desktop_Net8.Test.Controls
{
    partial class ctrlSecheduledTest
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlSecheduledTest));
            groupBox1 = new GroupBox();
            lblTestID = new Label();
            label3 = new Label();
            dtpTestDate = new DateTimePicker();
            lblFees = new Label();
            label12 = new Label();
            label11 = new Label();
            label10 = new Label();
            lblTrial = new Label();
            label8 = new Label();
            lblFullName = new Label();
            label6 = new Label();
            lblDrivingClass = new Label();
            label4 = new Label();
            lblLocalDrivingLicenseAppID = new Label();
            lblTitle = new Label();
            pictureBox1 = new PictureBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblTestID);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dtpTestDate);
            groupBox1.Controls.Add(lblFees);
            groupBox1.Controls.Add(label12);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(lblTrial);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(lblFullName);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(lblDrivingClass);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(lblLocalDrivingLicenseAppID);
            groupBox1.Controls.Add(lblTitle);
            groupBox1.Controls.Add(pictureBox1);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(403, 339);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Test Type";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // lblTestID
            // 
            lblTestID.AutoSize = true;
            lblTestID.Font = new Font("Microsoft Sans Serif", 9.75F);
            lblTestID.Location = new Point(112, 302);
            lblTestID.Name = "lblTestID";
            lblTestID.Size = new Size(93, 16);
            lblTestID.TabIndex = 16;
            lblTestID.Text = "Not Taken Yet";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label3.Location = new Point(10, 302);
            label3.Name = "label3";
            label3.Size = new Size(73, 20);
            label3.TabIndex = 15;
            label3.Text = "Test ID:";
            // 
            // dtpTestDate
            // 
            dtpTestDate.Location = new Point(112, 252);
            dtpTestDate.Name = "dtpTestDate";
            dtpTestDate.Size = new Size(153, 23);
            dtpTestDate.TabIndex = 14;
            dtpTestDate.Value = new DateTime(2026, 10, 26, 0, 0, 0, 0);
            dtpTestDate.ValueChanged += dtpTestDate_ValueChanged;
            // 
            // lblFees
            // 
            lblFees.AutoSize = true;
            lblFees.Font = new Font("Microsoft Sans Serif", 9.75F);
            lblFees.Location = new Point(112, 278);
            lblFees.Name = "lblFees";
            lblFees.Size = new Size(36, 16);
            lblFees.TabIndex = 13;
            lblFees.Text = "[$$$]";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label12.Location = new Point(10, 278);
            label12.Name = "label12";
            label12.Size = new Size(54, 20);
            label12.TabIndex = 12;
            label12.Text = "Fees:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label11.Location = new Point(10, 225);
            label11.Name = "label11";
            label11.Size = new Size(48, 20);
            label11.TabIndex = 11;
            label11.Text = "Trial:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label10.Location = new Point(10, 197);
            label10.Name = "label10";
            label10.Size = new Size(60, 20);
            label10.TabIndex = 10;
            label10.Text = "Name:";
            // 
            // lblTrial
            // 
            lblTrial.AutoSize = true;
            lblTrial.Font = new Font("Microsoft Sans Serif", 9.75F);
            lblTrial.Location = new Point(112, 225);
            lblTrial.Name = "lblTrial";
            lblTrial.Size = new Size(29, 16);
            lblTrial.TabIndex = 9;
            lblTrial.Text = "[??]";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label8.Location = new Point(10, 252);
            label8.Name = "label8";
            label8.Size = new Size(53, 20);
            label8.TabIndex = 8;
            label8.Text = "Date:";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Microsoft Sans Serif", 9.75F);
            lblFullName.Location = new Point(112, 197);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(64, 16);
            lblFullName.TabIndex = 7;
            lblFullName.Text = "[???????]";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label6.Location = new Point(10, 170);
            label6.Name = "label6";
            label6.Size = new Size(81, 20);
            label6.TabIndex = 6;
            label6.Text = "D. Class:";
            // 
            // lblDrivingClass
            // 
            lblDrivingClass.AutoSize = true;
            lblDrivingClass.Font = new Font("Microsoft Sans Serif", 9.75F);
            lblDrivingClass.Location = new Point(112, 170);
            lblDrivingClass.Name = "lblDrivingClass";
            lblDrivingClass.Size = new Size(64, 16);
            lblDrivingClass.TabIndex = 5;
            lblDrivingClass.Text = "[???????]";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label4.Location = new Point(10, 145);
            label4.Name = "label4";
            label4.Size = new Size(103, 20);
            label4.TabIndex = 4;
            label4.Text = "D.L.App.ID:";
            // 
            // lblLocalDrivingLicenseAppID
            // 
            lblLocalDrivingLicenseAppID.AutoSize = true;
            lblLocalDrivingLicenseAppID.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            lblLocalDrivingLicenseAppID.Location = new Point(112, 145);
            lblLocalDrivingLicenseAppID.Name = "lblLocalDrivingLicenseAppID";
            lblLocalDrivingLicenseAppID.Size = new Size(36, 17);
            lblLocalDrivingLicenseAppID.TabIndex = 3;
            lblLocalDrivingLicenseAppID.Text = "[??]";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(93, 94);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(233, 37);
            lblTitle.TabIndex = 2;
            lblTitle.Text = "Schedule Test";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(125, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(169, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // ctrlSecheduledTest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(groupBox1);
            Name = "ctrlSecheduledTest";
            Size = new Size(409, 348);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label lblTestID;
        private Label label3;
        private DateTimePicker dtpTestDate;
        private Label lblFees;
        private Label label12;
        private Label label11;
        private Label label10;
        private Label lblTrial;
        private Label label8;
        private Label lblFullName;
        private Label label6;
        private Label lblDrivingClass;
        private Label label4;
        private Label lblLocalDrivingLicenseAppID;
        private Label lblTitle;
        private PictureBox pictureBox1;
    }
}
