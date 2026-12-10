namespace DVLD_Desktop_Net8.Drivers
{
    partial class fmListDrivers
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmListDrivers));
            cbFilterBy = new ComboBox();
            btnClose = new Button();
            lblTotalRecords = new Label();
            dgvDrivers = new DataGridView();
            label2 = new Label();
            lblTitle = new Label();
            pbPersonImage = new PictureBox();
            txtFilterValue = new TextBox();
            cmsDrivers = new ContextMenuStrip(components);
            showDetailsToolStripMenuItem = new ToolStripMenuItem();
            issueInternationalLicenseToolStripMenuItem = new ToolStripMenuItem();
            showPersonLicenseHistoryToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)dgvDrivers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).BeginInit();
            cmsDrivers.SuspendLayout();
            SuspendLayout();
            // 
            // cbFilterBy
            // 
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Location = new Point(113, 144);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(199, 23);
            cbFilterBy.TabIndex = 22;
            // 
            // btnClose
            // 
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 10F);
            btnClose.Image = (Image)resources.GetObject("btnClose.Image");
            btnClose.ImageAlign = ContentAlignment.MiddleLeft;
            btnClose.Location = new Point(940, 422);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(117, 32);
            btnClose.TabIndex = 19;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // lblTotalRecords
            // 
            lblTotalRecords.AutoSize = true;
            lblTotalRecords.Font = new Font("Microsoft Sans Serif", 12F);
            lblTotalRecords.Location = new Point(12, 428);
            lblTotalRecords.Name = "lblTotalRecords";
            lblTotalRecords.Size = new Size(27, 20);
            lblTotalRecords.TabIndex = 18;
            lblTotalRecords.Text = "??";
            // 
            // dgvDrivers
            // 
            dgvDrivers.BackgroundColor = Color.White;
            dgvDrivers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDrivers.Location = new Point(12, 173);
            dgvDrivers.Name = "dgvDrivers";
            dgvDrivers.Size = new Size(1045, 243);
            dgvDrivers.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(12, 143);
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
            lblTitle.Location = new Point(452, 96);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(255, 37);
            lblTitle.TabIndex = 13;
            lblTitle.Text = "Manage Drivers";
            // 
            // pbPersonImage
            // 
            pbPersonImage.Image = (Image)resources.GetObject("pbPersonImage.Image");
            pbPersonImage.Location = new Point(489, 2);
            pbPersonImage.Name = "pbPersonImage";
            pbPersonImage.Size = new Size(169, 91);
            pbPersonImage.SizeMode = PictureBoxSizeMode.StretchImage;
            pbPersonImage.TabIndex = 12;
            pbPersonImage.TabStop = false;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(328, 144);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(223, 23);
            txtFilterValue.TabIndex = 16;
            // 
            // cmsDrivers
            // 
            cmsDrivers.Items.AddRange(new ToolStripItem[] { showDetailsToolStripMenuItem, issueInternationalLicenseToolStripMenuItem, showPersonLicenseHistoryToolStripMenuItem });
            cmsDrivers.Name = "cmsDrivers";
            cmsDrivers.Size = new Size(226, 70);
            // 
            // showDetailsToolStripMenuItem
            // 
            showDetailsToolStripMenuItem.Name = "showDetailsToolStripMenuItem";
            showDetailsToolStripMenuItem.Size = new Size(225, 22);
            showDetailsToolStripMenuItem.Text = "&Show Person Info";
            // 
            // issueInternationalLicenseToolStripMenuItem
            // 
            issueInternationalLicenseToolStripMenuItem.Name = "issueInternationalLicenseToolStripMenuItem";
            issueInternationalLicenseToolStripMenuItem.Size = new Size(225, 22);
            issueInternationalLicenseToolStripMenuItem.Text = "Issue International License";
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            showPersonLicenseHistoryToolStripMenuItem.Size = new Size(225, 22);
            showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
            // 
            // fmListDrivers
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1069, 463);
            Controls.Add(cbFilterBy);
            Controls.Add(btnClose);
            Controls.Add(lblTotalRecords);
            Controls.Add(dgvDrivers);
            Controls.Add(label2);
            Controls.Add(lblTitle);
            Controls.Add(pbPersonImage);
            Controls.Add(txtFilterValue);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmListDrivers";
            Text = "List Drivers";
            Load += fmListDrivers_Load;
            ((System.ComponentModel.ISupportInitialize)dgvDrivers).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbPersonImage).EndInit();
            cmsDrivers.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cbFilterBy;
        private Button btnClose;
        private Label lblTotalRecords;
        private DataGridView dgvDrivers;
        private Label label2;
        private Label lblTitle;
        private PictureBox pbPersonImage;
        private TextBox txtFilterValue;
        private ContextMenuStrip cmsDrivers;
        private ToolStripMenuItem showDetailsToolStripMenuItem;
        private ToolStripMenuItem issueInternationalLicenseToolStripMenuItem;
        private ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;
    }
}