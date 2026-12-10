namespace DVLD_Desktop_Net8.License
{
    partial class fmShowPersonLicenseHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmShowPersonLicenseHistory));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            ucPersonCardWithFilter1 = new DVLD_Desktop_Net8.People.Control.ucPersonCardWithFilter();
            ctrlDriverLicenses1 = new DVLD_Desktop_Net8.License.Controls.ctrlDriverLicenses();
            btClose = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(344, -1);
            label1.Name = "label1";
            label1.Size = new Size(249, 37);
            label1.TabIndex = 0;
            label1.Text = "License History";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(774, 115);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(97, 173);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // ucPersonCardWithFilter1
            // 
            ucPersonCardWithFilter1.BackColor = Color.White;
            ucPersonCardWithFilter1.Location = new Point(5, 30);
            ucPersonCardWithFilter1.Name = "ucPersonCardWithFilter1";
            ucPersonCardWithFilter1.Size = new Size(763, 271);
            ucPersonCardWithFilter1.TabIndex = 2;
            // 
            // ctrlDriverLicenses1
            // 
            ctrlDriverLicenses1.BackColor = Color.White;
            ctrlDriverLicenses1.Location = new Point(5, 294);
            ctrlDriverLicenses1.Name = "ctrlDriverLicenses1";
            ctrlDriverLicenses1.Size = new Size(860, 296);
            ctrlDriverLicenses1.TabIndex = 3;
            // 
            // btClose
            // 
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI", 10F);
            btClose.Image = (Image)resources.GetObject("btClose.Image");
            btClose.ImageAlign = ContentAlignment.MiddleLeft;
            btClose.Location = new Point(734, 583);
            btClose.Name = "btClose";
            btClose.Size = new Size(117, 32);
            btClose.TabIndex = 41;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            // 
            // fmShowPersonLicenseHistory
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(894, 627);
            Controls.Add(btClose);
            Controls.Add(label1);
            Controls.Add(ctrlDriverLicenses1);
            Controls.Add(ucPersonCardWithFilter1);
            Controls.Add(pictureBox1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmShowPersonLicenseHistory";
            Text = "Show Person License History";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private People.Control.ucPersonCardWithFilter ucPersonCardWithFilter1;
        private Controls.ctrlDriverLicenses ctrlDriverLicenses1;
        private Button btClose;
    }
}