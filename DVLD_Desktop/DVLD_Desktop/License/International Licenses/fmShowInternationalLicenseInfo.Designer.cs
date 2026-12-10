namespace DVLD_Desktop_Net8.License.International_Licenses
{
    partial class fmShowInternationalLicenseInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmShowInternationalLicenseInfo));
            label1 = new Label();
            btClose = new Button();
            pictureBox1 = new PictureBox();
            ctrlDriverInternationalLicenseInfo1 = new DVLD_Desktop_Net8.License.International_Licenses.Controls.ctrlDriverInternationalLicenseInfo();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(210, 94);
            label1.Name = "label1";
            label1.Size = new Size(499, 37);
            label1.TabIndex = 39;
            label1.Text = "Driver International License Info";
            // 
            // btClose
            // 
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI", 10F);
            btClose.Image = (Image)resources.GetObject("btClose.Image");
            btClose.ImageAlign = ContentAlignment.MiddleLeft;
            btClose.Location = new Point(748, 345);
            btClose.Name = "btClose";
            btClose.Size = new Size(117, 32);
            btClose.TabIndex = 40;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(365, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(169, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 41;
            pictureBox1.TabStop = false;
            // 
            // ctrlDriverInternationalLicenseInfo1
            // 
            ctrlDriverInternationalLicenseInfo1.BackColor = Color.White;
            ctrlDriverInternationalLicenseInfo1.Location = new Point(9, 125);
            ctrlDriverInternationalLicenseInfo1.Name = "ctrlDriverInternationalLicenseInfo1";
            ctrlDriverInternationalLicenseInfo1.Size = new Size(856, 214);
            ctrlDriverInternationalLicenseInfo1.TabIndex = 42;
            // 
            // fmShowInternationalLicenseInfo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(877, 385);
            Controls.Add(ctrlDriverInternationalLicenseInfo1);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(btClose);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmShowInternationalLicenseInfo";
            Text = "Show International License Info";
            Load += fmShowInternationalLicenseInfo_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btClose;
        private PictureBox pictureBox1;
        private Controls.ctrlDriverInternationalLicenseInfo ctrlDriverInternationalLicenseInfo1;
    }
}