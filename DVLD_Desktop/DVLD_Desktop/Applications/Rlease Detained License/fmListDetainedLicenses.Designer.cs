namespace DVLD_Desktop_Net8.Applications.Rlease_Detained_License
{
    partial class fmListDetainedLicenses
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmListDetainedLicenses));
            pbPersonImage = new PictureBox();
            lblTitle = new Label();
            label2 = new Label();
            cbIsReleased = new ComboBox();
            txtFilterValue = new TextBox();
            dgvDetainedLicenses = new DataGridView();
            lblTotalRecords = new Label();
            btnClose = new Button();
            btnDetainLicense = new Button();
            btnReleaseDetainedLicense = new Button();
            cbFilterBy = new ComboBox();
            cmsApplications = new ContextMenuStrip(components);
            PesonDetailsToolStripMenuItem = new ToolStripMenuItem();
            showDetailsToolStripMenuItem = new ToolStripMenuItem();
            showPersonLicenseHistoryToolStripMenuItem = new ToolStripMenuItem();
            releaseDetainedLicenseToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetainedLicenses).BeginInit();
            cmsApplications.SuspendLayout();
            SuspendLayout();
            // 
            // pbPersonImage
            // 
            pbPersonImage.Image = (Image)resources.GetObject("pbPersonImage.Image");
            pbPersonImage.Location = new Point(491, 12);
            pbPersonImage.Name = "pbPersonImage";
            pbPersonImage.Size = new Size(169, 91);
            pbPersonImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPersonImage.TabIndex = 0;
            pbPersonImage.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(398, 106);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(359, 37);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "List Detained Licenses";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(12, 155);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 2;
            label2.Text = "Filter By:";
            // 
            // cbIsReleased
            // 
            cbIsReleased.DropDownStyle = ComboBoxStyle.DropDownList;
            cbIsReleased.FormattingEnabled = true;
            cbIsReleased.Location = new Point(328, 156);
            cbIsReleased.Name = "cbIsReleased";
            cbIsReleased.Size = new Size(121, 23);
            cbIsReleased.TabIndex = 4;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(328, 156);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(223, 23);
            txtFilterValue.TabIndex = 5;
            // 
            // dgvDetainedLicenses
            // 
            dgvDetainedLicenses.BackgroundColor = Color.White;
            dgvDetainedLicenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetainedLicenses.Location = new Point(12, 185);
            dgvDetainedLicenses.Name = "dgvDetainedLicenses";
            dgvDetainedLicenses.Size = new Size(1007, 219);
            dgvDetainedLicenses.TabIndex = 6;
            // 
            // lblTotalRecords
            // 
            lblTotalRecords.AutoSize = true;
            lblTotalRecords.Font = new Font("Microsoft Sans Serif", 12F);
            lblTotalRecords.Location = new Point(12, 416);
            lblTotalRecords.Name = "lblTotalRecords";
            lblTotalRecords.Size = new Size(27, 20);
            lblTotalRecords.TabIndex = 7;
            lblTotalRecords.Text = "??";
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.Image = (Image)resources.GetObject("btnClose.Image");
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(902, 410);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(117, 32);
            btnClose.TabIndex = 8;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // btnDetainLicense
            // 
            btnDetainLicense.FlatStyle = FlatStyle.Flat;
            btnDetainLicense.Image = (Image)resources.GetObject("btnDetainLicense.Image");
            btnDetainLicense.Location = new Point(951, 117);
            btnDetainLicense.Name = "btnDetainLicense";
            btnDetainLicense.Size = new Size(68, 62);
            btnDetainLicense.TabIndex = 9;
            btnDetainLicense.UseVisualStyleBackColor = true;
            // 
            // btnReleaseDetainedLicense
            // 
            btnReleaseDetainedLicense.FlatStyle = FlatStyle.Flat;
            btnReleaseDetainedLicense.Image = (Image)resources.GetObject("btnReleaseDetainedLicense.Image");
            btnReleaseDetainedLicense.Location = new Point(868, 117);
            btnReleaseDetainedLicense.Name = "btnReleaseDetainedLicense";
            btnReleaseDetainedLicense.Size = new Size(68, 62);
            btnReleaseDetainedLicense.TabIndex = 10;
            btnReleaseDetainedLicense.UseVisualStyleBackColor = true;
            // 
            // cbFilterBy
            // 
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Location = new Point(113, 156);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(199, 23);
            cbFilterBy.TabIndex = 11;
            // 
            // cmsApplications
            // 
            cmsApplications.Items.AddRange(new ToolStripItem[] { PesonDetailsToolStripMenuItem, showDetailsToolStripMenuItem, showPersonLicenseHistoryToolStripMenuItem, releaseDetainedLicenseToolStripMenuItem });
            cmsApplications.Name = "cmsApplications";
            cmsApplications.Size = new Size(226, 92);
            // 
            // PesonDetailsToolStripMenuItem
            // 
            PesonDetailsToolStripMenuItem.Name = "PesonDetailsToolStripMenuItem";
            PesonDetailsToolStripMenuItem.Size = new Size(225, 22);
            PesonDetailsToolStripMenuItem.Text = "Show Person Details";
            // 
            // showDetailsToolStripMenuItem
            // 
            showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            showDetailsToolStripMenuItem.Size = new Size(225, 22);
            showDetailsToolStripMenuItem.Text = "&Show License Details";
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            showPersonLicenseHistoryToolStripMenuItem.Size = new Size(225, 22);
            showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
            // 
            // releaseDetainedLicenseToolStripMenuItem
            // 
            releaseDetainedLicenseToolStripMenuItem.Name = "releaseDetainedLicenseToolStripMenuItem";
            releaseDetainedLicenseToolStripMenuItem.Size = new Size(225, 22);
            releaseDetainedLicenseToolStripMenuItem.Text = "Release Detained License";
            // 
            // fmListDetainedLicenses
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1026, 453);
            Controls.Add(cbFilterBy);
            Controls.Add(btnReleaseDetainedLicense);
            Controls.Add(btnDetainLicense);
            Controls.Add(btnClose);
            Controls.Add(lblTotalRecords);
            Controls.Add(dgvDetainedLicenses);
            Controls.Add(cbIsReleased);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            Controls.Add(pbPersonImage);
            Controls.Add(txtFilterValue);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmListDetainedLicenses";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "List Detained Licenses";
            Load += fmListDetainedLicenses_Load;
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetainedLicenses).EndInit();
            cmsApplications.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbPersonImage;
        private Label lblTitle;
        private Label label2;
        private ComboBox cbIsReleased;
        private TextBox txtFilterValue;
        private DataGridView dgvDetainedLicenses;
        private Label lblTotalRecords;
        private Button btnClose;
        private Button btnDetainLicense;
        private Button btnReleaseDetainedLicense;
        private ComboBox cbFilterBy;
        private ContextMenuStrip cmsApplications;
        private ToolStripMenuItem PesonDetailsToolStripMenuItem;
        private ToolStripMenuItem showDetailsToolStripMenuItem;
        private ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
        private ToolStripMenuItem releaseDetainedLicenseToolStripMenuItem;
    }
}