namespace DVLD_Desktop_Net8.Applications.International_License
{
    partial class fmListInternationalLicesnseApplications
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmListInternationalLicesnseApplications));
            cbFilterBy = new ComboBox();
            btnNewApplication = new Button();
            btnClose = new Button();
            labRecordsCount = new Label();
            dgvInternationalLicenses = new DataGridView();
            cbIsReleased = new ComboBox();
            label2 = new Label();
            lblTitle = new Label();
            pbPersonImage = new PictureBox();
            txtFilterValue = new TextBox();
            cmsApplications = new ContextMenuStrip(components);
            showPersonDetailsToolStripMenuItem = new ToolStripMenuItem();
            listInternationalLicesnseApplicationsToolStripMenuItem = new ToolStripMenuItem();
            showPersonLicenseHistoryToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvInternationalLicenses).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).BeginInit();
            cmsApplications.SuspendLayout();
            SuspendLayout();
            // 
            // cbFilterBy
            // 
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Location = new Point(103, 145);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(199, 23);
            cbFilterBy.TabIndex = 22;
            // 
            // btnNewApplication
            // 
            btnNewApplication.FlatStyle = FlatStyle.Flat;
            btnNewApplication.Image = (Image)resources.GetObject("btnNewApplication.Image");
            btnNewApplication.Location = new Point(1051, 116);
            btnNewApplication.Name = "btnNewApplication";
            btnNewApplication.Size = new Size(68, 62);
            btnNewApplication.TabIndex = 20;
            btnNewApplication.UseVisualStyleBackColor = true;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.Image = (Image)resources.GetObject("btnClose.Image");
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(1002, 405);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(117, 32);
            btnClose.TabIndex = 19;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // labRecordsCount
            // 
            labRecordsCount.AutoSize = true;
            labRecordsCount.Font = new Font("Microsoft Sans Serif", 12F);
            labRecordsCount.Location = new Point(17, 411);
            labRecordsCount.Name = "labRecordsCount";
            labRecordsCount.Size = new Size(27, 20);
            labRecordsCount.TabIndex = 18;
            labRecordsCount.Text = "??";
            // 
            // dgvInternationalLicenses
            // 
            dgvInternationalLicenses.BackgroundColor = Color.White;
            dgvInternationalLicenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInternationalLicenses.Location = new Point(17, 184);
            dgvInternationalLicenses.Name = "dgvInternationalLicenses";
            dgvInternationalLicenses.Size = new Size(1102, 215);
            dgvInternationalLicenses.TabIndex = 17;
            // 
            // cbIsReleased
            // 
            cbIsReleased.DropDownStyle = ComboBoxStyle.DropDownList;
            cbIsReleased.FormattingEnabled = true;
            cbIsReleased.Location = new Point(311, 145);
            cbIsReleased.Name = "cbIsReleased";
            cbIsReleased.Size = new Size(121, 23);
            cbIsReleased.TabIndex = 15;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(17, 148);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 14;
            label2.Text = "Filter By:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Microsoft Sans Serif", 24F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(377, 97);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(528, 37);
            lblTitle.TabIndex = 13;
            lblTitle.Text = "International License Applications";
            // 
            // pbPersonImage
            // 
            pbPersonImage.Image = (Image)resources.GetObject("pbPersonImage.Image");
            pbPersonImage.Location = new Point(545, 3);
            pbPersonImage.Name = "pbPersonImage";
            pbPersonImage.Size = new Size(169, 91);
            pbPersonImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPersonImage.TabIndex = 12;
            pbPersonImage.TabStop = false;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(311, 145);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(223, 23);
            txtFilterValue.TabIndex = 16;
            // 
            // cmsApplications
            // 
            cmsApplications.Items.AddRange(new ToolStripItem[] { showPersonDetailsToolStripMenuItem, listInternationalLicesnseApplicationsToolStripMenuItem, showPersonLicenseHistoryToolStripMenuItem });
            cmsApplications.Name = "cmsApplications";
            cmsApplications.Size = new Size(226, 70);
            // 
            // showPersonDetailsToolStripMenuItem
            // 
            showPersonDetailsToolStripMenuItem.Name = "showPersonDetailsToolStripMenuItem";
            showPersonDetailsToolStripMenuItem.Size = new Size(225, 22);
            showPersonDetailsToolStripMenuItem.Text = "Show Person Details";
            // 
            // listInternationalLicesnseApplicationsToolStripMenuItem
            // 
            listInternationalLicesnseApplicationsToolStripMenuItem.Name = "listInternationalLicesnseApplicationsToolStripMenuItem";
            listInternationalLicesnseApplicationsToolStripMenuItem.Size = new Size(225, 22);
            listInternationalLicesnseApplicationsToolStripMenuItem.Text = "&Show License Details";
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            showPersonLicenseHistoryToolStripMenuItem.Size = new Size(225, 22);
            showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
            showPersonLicenseHistoryToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
            // 
            // fmListInternationalLicesnseApplications
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1129, 442);
            Controls.Add(cbFilterBy);
            Controls.Add(btnNewApplication);
            Controls.Add(btnClose);
            Controls.Add(labRecordsCount);
            Controls.Add(dgvInternationalLicenses);
            Controls.Add(cbIsReleased);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            Controls.Add(pbPersonImage);
            Controls.Add(txtFilterValue);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmListInternationalLicesnseApplications";
            Text = "List International Licesnse Applications";
            ((System.ComponentModel.ISupportInitialize)dgvInternationalLicenses).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).EndInit();
            cmsApplications.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbFilterBy;
        private Button btnNewApplication;
        private Button btnClose;
        private Label labRecordsCount;
        private DataGridView dgvInternationalLicenses;
        private ComboBox cbIsReleased;
        private Label label2;
        private Label lblTitle;
        private PictureBox pbPersonImage;
        private TextBox txtFilterValue;
        private ContextMenuStrip cmsApplications;
        private ToolStripMenuItem showPersonDetailsToolStripMenuItem;
        private ToolStripMenuItem listInternationalLicesnseApplicationsToolStripMenuItem;
        private ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
    }
}