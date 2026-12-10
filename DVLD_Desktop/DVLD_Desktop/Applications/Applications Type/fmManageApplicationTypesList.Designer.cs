namespace DVLD_Desktop_Net8.Application
{
    partial class fmManageApplicationTypesList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(fmManageApplicationTypesList));
            lblTitle = new Label();
            pbApplicationTypesmage = new PictureBox();
            dgvApplicationTypes = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            editApplicationTypeToolStripMenuItem = new ToolStripMenuItem();
            btClose = new Button();
            labRecordsCount = new Label();
            ((System.ComponentModel.ISupportInitialize)pbApplicationTypesmage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvApplicationTypes).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(192, 0, 0);
            lblTitle.Location = new Point(100, 106);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(381, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Manage Application Types";
            // 
            // pbApplicationTypesmage
            // 
            pbApplicationTypesmage.Image = (Image)resources.GetObject("pbApplicationTypesmage.Image");
            pbApplicationTypesmage.Location = new Point(208, 12);
            pbApplicationTypesmage.Name = "pbApplicationTypesmage";
            pbApplicationTypesmage.Size = new Size(169, 91);
            pbApplicationTypesmage.SizeMode = PictureBoxSizeMode.Zoom;
            pbApplicationTypesmage.TabIndex = 1;
            pbApplicationTypesmage.TabStop = false;
            // 
            // dgvApplicationTypes
            // 
            dgvApplicationTypes.BackgroundColor = Color.White;
            dgvApplicationTypes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApplicationTypes.ContextMenuStrip = contextMenuStrip1;
            dgvApplicationTypes.Location = new Point(20, 158);
            dgvApplicationTypes.Name = "dgvApplicationTypes";
            dgvApplicationTypes.Size = new Size(552, 215);
            dgvApplicationTypes.TabIndex = 2;
            dgvApplicationTypes.CellMouseDown += dgvApplicationTypes_CellMouseDown;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { editApplicationTypeToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(186, 26);
            contextMenuStrip1.Opening += contextMenuStrip1_Opening;
            // 
            // editApplicationTypeToolStripMenuItem
            // 
            editApplicationTypeToolStripMenuItem.Name = "editApplicationTypeToolStripMenuItem";
            editApplicationTypeToolStripMenuItem.Size = new Size(185, 22);
            editApplicationTypeToolStripMenuItem.Text = "Edit Application Type";
            editApplicationTypeToolStripMenuItem.Click += editApplicationTypeToolStripMenuItem_Click;
            // 
            // btClose
            // 
            btClose.FlatStyle = FlatStyle.Flat;
            btClose.Font = new Font("Segoe UI", 10F);
            btClose.Image = (Image)resources.GetObject("btClose.Image");
            btClose.ImageAlign = ContentAlignment.MiddleLeft;
            btClose.Location = new Point(455, 379);
            btClose.Name = "btClose";
            btClose.Size = new Size(117, 32);
            btClose.TabIndex = 4;
            btClose.Text = "Close";
            btClose.UseVisualStyleBackColor = true;
            btClose.Click += btClose_Click;
            // 
            // labRecordsCount
            // 
            labRecordsCount.AutoSize = true;
            labRecordsCount.Font = new Font("Segoe UI", 11F);
            labRecordsCount.Location = new Point(20, 385);
            labRecordsCount.Name = "labRecordsCount";
            labRecordsCount.Size = new Size(23, 20);
            labRecordsCount.TabIndex = 5;
            labRecordsCount.Text = "??";
            // 
            // fmManageApplicationTypesList
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(588, 436);
            Controls.Add(dgvApplicationTypes);
            Controls.Add(labRecordsCount);
            Controls.Add(btClose);
            Controls.Add(pbApplicationTypesmage);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Name = "fmManageApplicationTypesList";
            Text = "Manage Application Types";
            Load += fmManageApplicationTypes_Load;
            ((System.ComponentModel.ISupportInitialize)pbApplicationTypesmage).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvApplicationTypes).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private PictureBox pbApplicationTypesmage;
        private DataGridView dgvApplicationTypes;
        private Button btClose;
        private Label labRecordsCount;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem editApplicationTypeToolStripMenuItem;
    }
}