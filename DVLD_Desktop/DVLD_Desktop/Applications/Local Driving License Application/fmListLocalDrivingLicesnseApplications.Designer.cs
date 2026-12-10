namespace DVLD_Desktop_Net8.Local_Driving_License_Application
{
    partial class fmListLocalDrivingLicesnseApplications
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmListLocalDrivingLicesnseApplications));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            dgvLocalDrivingLicenseApplicationList = new DataGridView();
            cmsLocalDrivingLicenseApplications = new ContextMenuStrip(components);
            showApplicationDetailsToolStripMenuItem = new ToolStripMenuItem();
            editApplicationToolStripMenuItem = new ToolStripMenuItem();
            deleteApplicationToolStripMenuItem = new ToolStripMenuItem();
            cancelApplicationToolStripMenuItem = new ToolStripMenuItem();
            scheduleTestsToolStripMenuItem = new ToolStripMenuItem();
            scheduleVisionTestToolStripMenuItem = new ToolStripMenuItem();
            scheduleWrittenTestToolStripMenuItem = new ToolStripMenuItem();
            scheduleStreetTestToolStripMenuItem = new ToolStripMenuItem();
            issueDrivingLicenseToolStripMenuItem = new ToolStripMenuItem();
            showLicenseToolStripMenuItem = new ToolStripMenuItem();
            showPersonLicenseHistoryToolStripMenuItem = new ToolStripMenuItem();
            labRecordsCount = new Label();
            btClose = new Button();
            txtFilterValue = new TextBox();
            cbFilterBy = new ComboBox();
            label2 = new Label();
            btAddNew = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvLocalDrivingLicenseApplicationList).BeginInit();
            cmsLocalDrivingLicenseApplications.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(529, 2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(169, 91);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(192, 0, 0);
            label1.Location = new Point(346, 96);
            label1.Name = "label1";
            label1.Size = new Size(525, 40);
            label1.TabIndex = 6;
            label1.Text = "Local Driving License Application List";
            // 
            // dgvLocalDrivingLicenseApplicationList
            // 
            dgvLocalDrivingLicenseApplicationList.BackgroundColor = Color.White;
            dgvLocalDrivingLicenseApplicationList.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLocalDrivingLicenseApplicationList.ContextMenuStrip = cmsLocalDrivingLicenseApplications;
            dgvLocalDrivingLicenseApplicationList.Location = new Point(27, 189);
            dgvLocalDrivingLicenseApplicationList.Name = "dgvLocalDrivingLicenseApplicationList";
            dgvLocalDrivingLicenseApplicationList.Size = new Size(1081, 211);
            dgvLocalDrivingLicenseApplicationList.TabIndex = 2;
            dgvLocalDrivingLicenseApplicationList.CellContentClick += dgvLocalDrivingLicenseApplicationList_CellContentClick;
            dgvLocalDrivingLicenseApplicationList.CellMouseDown += dataGridView1_CellMouseDown;
            dgvLocalDrivingLicenseApplicationList.MouseDown += dgvLocalDrivingLicenseApplicationList_MouseDown;
            // 
            // cmsLocalDrivingLicenseApplications
            // 
            cmsLocalDrivingLicenseApplications.Items.AddRange(new ToolStripItem[] { showApplicationDetailsToolStripMenuItem, editApplicationToolStripMenuItem, deleteApplicationToolStripMenuItem, cancelApplicationToolStripMenuItem, scheduleTestsToolStripMenuItem, issueDrivingLicenseToolStripMenuItem, showLicenseToolStripMenuItem, showPersonLicenseHistoryToolStripMenuItem });
            cmsLocalDrivingLicenseApplications.Name = "cmsLocalDrivingLicenseApplications";
            cmsLocalDrivingLicenseApplications.Size = new Size(246, 180);
            cmsLocalDrivingLicenseApplications.Opening += cmsLocalDrivingLicenseApplications_Opening;
            // 
            // showApplicationDetailsToolStripMenuItem
            // 
            showApplicationDetailsToolStripMenuItem.Name = "showApplicationDetailsToolStripMenuItem";
            showApplicationDetailsToolStripMenuItem.Size = new Size(245, 22);
            showApplicationDetailsToolStripMenuItem.Text = "&Show Application Details";
            showApplicationDetailsToolStripMenuItem.Click += showApplicationDetailsToolStripMenuItem_Click;
            // 
            // editApplicationToolStripMenuItem
            // 
            editApplicationToolStripMenuItem.Name = "editApplicationToolStripMenuItem";
            editApplicationToolStripMenuItem.Size = new Size(245, 22);
            editApplicationToolStripMenuItem.Text = "&Edit Application";
            // 
            // deleteApplicationToolStripMenuItem
            // 
            deleteApplicationToolStripMenuItem.Name = "deleteApplicationToolStripMenuItem";
            deleteApplicationToolStripMenuItem.Size = new Size(245, 22);
            deleteApplicationToolStripMenuItem.Text = "&Delete Application";
            // 
            // cancelApplicationToolStripMenuItem
            // 
            cancelApplicationToolStripMenuItem.Name = "cancelApplicationToolStripMenuItem";
            cancelApplicationToolStripMenuItem.Size = new Size(245, 22);
            cancelApplicationToolStripMenuItem.Text = "&Cancel Application";
            cancelApplicationToolStripMenuItem.Click += cancelApplicationToolStripMenuItem_Click;
            // 
            // scheduleTestsToolStripMenuItem
            // 
            scheduleTestsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { scheduleVisionTestToolStripMenuItem, scheduleWrittenTestToolStripMenuItem, scheduleStreetTestToolStripMenuItem });
            scheduleTestsToolStripMenuItem.Name = "scheduleTestsToolStripMenuItem";
            scheduleTestsToolStripMenuItem.Size = new Size(245, 22);
            scheduleTestsToolStripMenuItem.Text = "Schedule &Tests";
            // 
            // scheduleVisionTestToolStripMenuItem
            // 
            scheduleVisionTestToolStripMenuItem.Name = "scheduleVisionTestToolStripMenuItem";
            scheduleVisionTestToolStripMenuItem.Size = new Size(187, 22);
            scheduleVisionTestToolStripMenuItem.Text = "Schedule Vision Test";
            scheduleVisionTestToolStripMenuItem.Click += scheduleVisionTestToolStripMenuItem_Click;
            // 
            // scheduleWrittenTestToolStripMenuItem
            // 
            scheduleWrittenTestToolStripMenuItem.Name = "scheduleWrittenTestToolStripMenuItem";
            scheduleWrittenTestToolStripMenuItem.Size = new Size(187, 22);
            scheduleWrittenTestToolStripMenuItem.Text = "Schedule Written Test";
            scheduleWrittenTestToolStripMenuItem.Click += scheduleWrittenTestToolStripMenuItem_Click;
            // 
            // scheduleStreetTestToolStripMenuItem
            // 
            scheduleStreetTestToolStripMenuItem.Name = "scheduleStreetTestToolStripMenuItem";
            scheduleStreetTestToolStripMenuItem.Size = new Size(187, 22);
            scheduleStreetTestToolStripMenuItem.Text = "Schedule Street Test";
            scheduleStreetTestToolStripMenuItem.Click += scheduleStreetTestToolStripMenuItem_Click;
            // 
            // issueDrivingLicenseToolStripMenuItem
            // 
            issueDrivingLicenseToolStripMenuItem.Name = "issueDrivingLicenseToolStripMenuItem";
            issueDrivingLicenseToolStripMenuItem.Size = new Size(245, 22);
            issueDrivingLicenseToolStripMenuItem.Text = "&Issue Driving License (First Time)";
            // 
            // showLicenseToolStripMenuItem
            // 
            showLicenseToolStripMenuItem.Name = "showLicenseToolStripMenuItem";
            showLicenseToolStripMenuItem.Size = new Size(245, 22);
            showLicenseToolStripMenuItem.Text = "Show &License";
            // 
            // showPersonLicenseHistoryToolStripMenuItem
            // 
            showPersonLicenseHistoryToolStripMenuItem.Name = "showPersonLicenseHistoryToolStripMenuItem";
            showPersonLicenseHistoryToolStripMenuItem.Size = new Size(245, 22);
            showPersonLicenseHistoryToolStripMenuItem.Text = "Show Person License History";
            // 
            // labRecordsCount
            // 
            labRecordsCount.AutoSize = true;
            labRecordsCount.Font = new Font("Segoe UI", 11F);
            labRecordsCount.Location = new Point(27, 412);
            labRecordsCount.Name = "labRecordsCount";
            labRecordsCount.Size = new Size(23, 20);
            labRecordsCount.TabIndex = 10;
            labRecordsCount.Text = "??";
            // 
            // btClose
            // 
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI", 10F);
            btClose.Image = (Image)resources.GetObject("btClose.Image");
            btClose.ImageAlign = ContentAlignment.MiddleLeft;
            btClose.Location = new Point(991, 406);
            btClose.Name = "btClose";
            btClose.Size = new Size(117, 32);
            btClose.TabIndex = 9;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            btClose.Click += btClose_Click;
            // 
            // txtFilterValue
            // 
            txtFilterValue.Location = new Point(242, 160);
            txtFilterValue.Name = "txtFilterValue";
            txtFilterValue.Size = new Size(171, 23);
            txtFilterValue.TabIndex = 14;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;
            // 
            // cbFilterBy
            // 
            cbFilterBy.FormattingEnabled = true;
            cbFilterBy.Items.AddRange(new object[] { "None", "L.D.L.App ID", "Driving Class", "National No", "Full Name", "Application Date", "Passed Tests", "Status" });
            cbFilterBy.Location = new Point(105, 160);
            cbFilterBy.Name = "cbFilterBy";
            cbFilterBy.Size = new Size(121, 23);
            cbFilterBy.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(27, 163);
            label2.Name = "label2";
            label2.Size = new Size(76, 21);
            label2.TabIndex = 12;
            label2.Text = "Filter By:";
            // 
            // btAddNew
            // 
            btAddNew.FlatStyle = FlatStyle.Flat;
            btAddNew.Image = (Image)resources.GetObject("btAddNew.Image");
            btAddNew.Location = new Point(1041, 112);
            btAddNew.Name = "btAddNew";
            btAddNew.Size = new Size(67, 71);
            btAddNew.TabIndex = 11;
            btAddNew.UseVisualStyleBackColor = true;
            btAddNew.Click += btAddNew_Click;
            // 
            // fmListLocalDrivingLicesnseApplications
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1139, 483);
            Controls.Add(dgvLocalDrivingLicenseApplicationList);
            Controls.Add(txtFilterValue);
            Controls.Add(cbFilterBy);
            Controls.Add(label2);
            Controls.Add(btAddNew);
            Controls.Add(pictureBox1);
            Controls.Add(label1);
            Controls.Add(labRecordsCount);
            Controls.Add(btClose);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmListLocalDrivingLicesnseApplications";
            Text = "Local Driving License Application List";
            Load += fmLocalDrivingLicenseApplicationList_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvLocalDrivingLicenseApplicationList).EndInit();
            cmsLocalDrivingLicenseApplications.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion



        private PictureBox pictureBox1;
        private Label label1;
        private DataGridView dgvLocalDrivingLicenseApplicationList;
        private ContextMenuStrip cmsLocalDrivingLicenseApplications;
        private Label labRecordsCount;
        private Button btClose;
        private TextBox txtFilterValue;
        private ComboBox cbFilterBy;
        private Label label2;
        private Button btAddNew;

        private ToolStripMenuItem showApplicationDetailsToolStripMenuItem;
        private ToolStripMenuItem editApplicationToolStripMenuItem;
        private ToolStripMenuItem deleteApplicationToolStripMenuItem;
        private ToolStripMenuItem cancelApplicationToolStripMenuItem;
        private ToolStripMenuItem scheduleTestsToolStripMenuItem;
        private ToolStripMenuItem scheduleVisionTestToolStripMenuItem;
        private ToolStripMenuItem scheduleWrittenTestToolStripMenuItem;
        private ToolStripMenuItem scheduleStreetTestToolStripMenuItem;
        private ToolStripMenuItem issueDrivingLicenseToolStripMenuItem;
        private ToolStripMenuItem showLicenseToolStripMenuItem;
        private ToolStripMenuItem showPersonLicenseHistoryToolStripMenuItem;


    }
}