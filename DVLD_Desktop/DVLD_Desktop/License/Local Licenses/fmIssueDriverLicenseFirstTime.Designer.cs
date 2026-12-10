namespace DVLD_Desktop_Net8.License.Local_Licenses
{
    partial class fmIssueDriverLicenseFirstTime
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmIssueDriverLicenseFirstTime));
            ctrlDrivingLicenseApplicationInfo1 = new DVLD_Desktop_Net8.Local_Driving_License_Application.NewFolder.ctrlDrivingLicenseApplicationInfo();
            label1 = new Label();
            txtNotes = new TextBox();
            btClose = new Button();
            btnIssueLicense = new Button();
            SuspendLayout();
            // 
            // ctrlDrivingLicenseApplicationInfo1
            // 
            ctrlDrivingLicenseApplicationInfo1.BackColor = Color.White;
            ctrlDrivingLicenseApplicationInfo1.Location = new Point(3, 1);
            ctrlDrivingLicenseApplicationInfo1.Name = "ctrlDrivingLicenseApplicationInfo1";
            ctrlDrivingLicenseApplicationInfo1.Size = new Size(674, 283);
            ctrlDrivingLicenseApplicationInfo1.TabIndex = 0;
            ctrlDrivingLicenseApplicationInfo1.Load += ctrlDrivingLicenseApplicationInfo1_Load;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label1.Location = new Point(12, 300);
            label1.Name = "label1";
            label1.Size = new Size(61, 20);
            label1.TabIndex = 1;
            label1.Text = "Notes:";
            // 
            // txtNotes
            // 
            txtNotes.Location = new Point(79, 290);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(583, 67);
            txtNotes.TabIndex = 2;
            // 
            // btClose
            // 
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI", 10F);
            btClose.Image = (Image)resources.GetObject("btClose.Image");
            btClose.ImageAlign = ContentAlignment.MiddleLeft;
            btClose.Location = new Point(346, 363);
            btClose.Name = "btClose";
            btClose.Size = new Size(117, 32);
            btClose.TabIndex = 40;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            // 
            // btnIssueLicense
            // 
            btnIssueLicense.FlatStyle = FlatStyle.Flat;
            btnIssueLicense.Font = new Font("Segoe UI", 10F);
            btnIssueLicense.Image = (Image)resources.GetObject("btnIssueLicense.Image");
            btnIssueLicense.ImageAlign = ContentAlignment.MiddleLeft;
            btnIssueLicense.Location = new Point(486, 363);
            btnIssueLicense.Name = "btnIssueLicense";
            btnIssueLicense.Size = new Size(177, 32);
            btnIssueLicense.TabIndex = 41;
            btnIssueLicense.Text = "Issue License";
            btnIssueLicense.UseVisualStyleBackColor = true;
            // 
            // fmIssueDriverLicenseFirstTime
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(680, 404);
            Controls.Add(btClose);
            Controls.Add(btnIssueLicense);
            Controls.Add(txtNotes);
            Controls.Add(label1);
            Controls.Add(ctrlDrivingLicenseApplicationInfo1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmIssueDriverLicenseFirstTime";
            Text = "Issue Driver License (First Time)";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Local_Driving_License_Application.NewFolder.ctrlDrivingLicenseApplicationInfo ctrlDrivingLicenseApplicationInfo1;
        private Label label1;
        private TextBox txtNotes;
        private Button btClose;
        private Button btnIssueLicense;
    }
}