namespace DVLD_Desktop_Net8.License.Controls
{
    partial class ctrlDriverLicenses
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
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            tcDriverLicenses = new TabControl();
            tpLocalLicenses = new TabPage();
            dgvLocalLicensesHistory = new DataGridView();
            label2 = new Label();
            tbInternationalLicenses = new TabPage();
            label1 = new Label();
            dgvInternationalLicensesHistory = new DataGridView();
            lblTotalRecords = new Label();
            cmsLocalLicenseHistory = new ContextMenuStrip(components);
            showLicenseInfoToolStripMenuItem1 = new ToolStripMenuItem();
            cmsInterenationalLicenseHistory = new ContextMenuStrip(components);
            InternationalLicenseHistorytoolStripMenuItem = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            tcDriverLicenses.SuspendLayout();
            tpLocalLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocalLicensesHistory).BeginInit();
            tbInternationalLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInternationalLicensesHistory).BeginInit();
            cmsLocalLicenseHistory.SuspendLayout();
            cmsInterenationalLicenseHistory.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(tcDriverLicenses);
            groupBox1.Controls.Add(lblTotalRecords);
            groupBox1.Font = new Font("Microsoft Sans Serif", 12F);
            groupBox1.Location = new Point(3, 3);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(842, 280);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Driver Licenses";
            // 
            // tcDriverLicenses
            // 
            tcDriverLicenses.Controls.Add(tpLocalLicenses);
            tcDriverLicenses.Controls.Add(tbInternationalLicenses);
            tcDriverLicenses.Location = new Point(6, 22);
            tcDriverLicenses.Name = "tcDriverLicenses";
            tcDriverLicenses.SelectedIndex = 0;
            tcDriverLicenses.Size = new Size(829, 230);
            tcDriverLicenses.TabIndex = 0;
            // 
            // tpLocalLicenses
            // 
            tpLocalLicenses.Controls.Add(dgvLocalLicensesHistory);
            tpLocalLicenses.Controls.Add(label2);
            tpLocalLicenses.Location = new Point(4, 29);
            tpLocalLicenses.Name = "tpLocalLicenses";
            tpLocalLicenses.Padding = new Padding(3);
            tpLocalLicenses.Size = new Size(821, 197);
            tpLocalLicenses.TabIndex = 0;
            tpLocalLicenses.Text = "Local";
            tpLocalLicenses.UseVisualStyleBackColor = true;
            // 
            // dgvLocalLicensesHistory
            // 
            dgvLocalLicensesHistory.BackgroundColor = Color.White;
            dgvLocalLicensesHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLocalLicensesHistory.Location = new Point(6, 36);
            dgvLocalLicensesHistory.Name = "dgvLocalLicensesHistory";
            dgvLocalLicensesHistory.Size = new Size(796, 150);
            dgvLocalLicensesHistory.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label2.Location = new Point(3, 13);
            label2.Name = "label2";
            label2.Size = new Size(194, 20);
            label2.TabIndex = 2;
            label2.Text = "Local Licenses History:";
            // 
            // tbInternationalLicenses
            // 
            tbInternationalLicenses.Controls.Add(label1);
            tbInternationalLicenses.Controls.Add(dgvInternationalLicensesHistory);
            tbInternationalLicenses.Location = new Point(4, 29);
            tbInternationalLicenses.Name = "tbInternationalLicenses";
            tbInternationalLicenses.Padding = new Padding(3);
            tbInternationalLicenses.Size = new Size(821, 197);
            tbInternationalLicenses.TabIndex = 1;
            tbInternationalLicenses.Text = "International";
            tbInternationalLicenses.UseVisualStyleBackColor = true;
            tbInternationalLicenses.Click += tabPage2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label1.Location = new Point(3, 13);
            label1.Name = "label1";
            label1.Size = new Size(253, 20);
            label1.TabIndex = 1;
            label1.Text = "International Licenses History:";
            // 
            // dgvInternationalLicensesHistory
            // 
            dgvInternationalLicensesHistory.BackgroundColor = Color.White;
            dgvInternationalLicensesHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInternationalLicensesHistory.Location = new Point(6, 36);
            dgvInternationalLicensesHistory.Name = "dgvInternationalLicensesHistory";
            dgvInternationalLicensesHistory.Size = new Size(796, 150);
            dgvInternationalLicensesHistory.TabIndex = 4;
            dgvInternationalLicensesHistory.CellContentClick += dgvInternationalLicensesHistory_CellContentClick;
            // 
            // lblTotalRecords
            // 
            lblTotalRecords.AutoSize = true;
            lblTotalRecords.Font = new Font("Microsoft Sans Serif", 12F);
            lblTotalRecords.Location = new Point(10, 255);
            lblTotalRecords.Name = "lblTotalRecords";
            lblTotalRecords.Size = new Size(27, 20);
            lblTotalRecords.TabIndex = 19;
            lblTotalRecords.Text = "??";
            // 
            // cmsLocalLicenseHistory
            // 
            cmsLocalLicenseHistory.Items.AddRange(new ToolStripItem[] { showLicenseInfoToolStripMenuItem1 });
            cmsLocalLicenseHistory.Name = "cmsLocalLicenseHistory";
            cmsLocalLicenseHistory.Size = new Size(170, 26);
            // 
            // showLicenseInfoToolStripMenuItem1
            // 
            showLicenseInfoToolStripMenuItem1.Name = "showLicenseInfoToolStripMenuItem1";
            showLicenseInfoToolStripMenuItem1.Size = new Size(169, 22);
            showLicenseInfoToolStripMenuItem1.Text = "Show License Info";
            // 
            // cmsInterenationalLicenseHistory
            // 
            cmsInterenationalLicenseHistory.Items.AddRange(new ToolStripItem[] { InternationalLicenseHistorytoolStripMenuItem });
            cmsInterenationalLicenseHistory.Name = "cmsInterenationalLicenseHistory";
            cmsInterenationalLicenseHistory.Size = new Size(170, 26);
            // 
            // InternationalLicenseHistorytoolStripMenuItem
            // 
            InternationalLicenseHistorytoolStripMenuItem.Name = "InternationalLicenseHistorytoolStripMenuItem";
            InternationalLicenseHistorytoolStripMenuItem.Size = new Size(169, 22);
            InternationalLicenseHistorytoolStripMenuItem.Text = "Show License Info";
            InternationalLicenseHistorytoolStripMenuItem.Click += InternationalLicenseHistorytoolStripMenuItem_Click_1;
            // 
            // ctrlDriverLicenses
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(groupBox1);
            Name = "ctrlDriverLicenses";
            Size = new Size(853, 287);
            Load += ctrlDriverLicenses_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            tcDriverLicenses.ResumeLayout(false);
            tpLocalLicenses.ResumeLayout(false);
            tpLocalLicenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLocalLicensesHistory).EndInit();
            tbInternationalLicenses.ResumeLayout(false);
            tbInternationalLicenses.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInternationalLicensesHistory).EndInit();
            cmsLocalLicenseHistory.ResumeLayout(false);
            cmsInterenationalLicenseHistory.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TabControl tcDriverLicenses;
        private TabPage tpLocalLicenses;
        private DataGridView dgvLocalLicensesHistory;
        private Label label2;
        private TabPage tbInternationalLicenses;
        private Label label1;
        private DataGridView dgvInternationalLicensesHistory;
        private Label lblTotalRecords;
        private ContextMenuStrip cmsLocalLicenseHistory;
        private ToolStripMenuItem showLicenseInfoToolStripMenuItem1;
        private ContextMenuStrip cmsInterenationalLicenseHistory;
        private ToolStripMenuItem InternationalLicenseHistorytoolStripMenuItem;
    }
}
