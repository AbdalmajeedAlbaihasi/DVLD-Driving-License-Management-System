namespace DVLD_Desktop_Net8.License.Local_Licenses.Controls
{
    partial class ctrlDriverLicenseInfoWithFilter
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ctrlDriverLicenseInfoWithFilter));
            ctrlDriverLicenseInfo1 = new ctrlDriverLicenseInfo();
            gbFilters = new GroupBox();
            btFind = new Button();
            label3 = new Label();
            txtLicenseID = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            gbFilters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // ctrlDriverLicenseInfo1
            // 
            ctrlDriverLicenseInfo1.BackColor = Color.White;
            ctrlDriverLicenseInfo1.Location = new Point(0, 62);
            ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            ctrlDriverLicenseInfo1.Size = new Size(867, 273);
            ctrlDriverLicenseInfo1.TabIndex = 0;
            // 
            // gbFilters
            // 
            gbFilters.Controls.Add(btFind);
            gbFilters.Controls.Add(label3);
            gbFilters.Controls.Add(txtLicenseID);
            gbFilters.Location = new Point(3, 3);
            gbFilters.Name = "gbFilters";
            gbFilters.Size = new Size(546, 64);
            gbFilters.TabIndex = 1;
            gbFilters.TabStop = false;
            gbFilters.Text = "Filter";
            // 
            // btFind
            // 
            btFind.FlatStyle = FlatStyle.Flat;
            btFind.Image = (Image)resources.GetObject("btFind.Image");
            btFind.Location = new Point(402, 14);
            btFind.Name = "btFind";
            btFind.Size = new Size(64, 39);
            btFind.TabIndex = 4;
            btFind.UseVisualStyleBackColor = true;
            btFind.Click += btFind_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold);
            label3.Location = new Point(6, 22);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 3;
            label3.Text = "LicenseID :";
            // 
            // txtLicenseID
            // 
            txtLicenseID.Location = new Point(121, 21);
            txtLicenseID.Name = "txtLicenseID";
            txtLicenseID.Size = new Size(223, 23);
            txtLicenseID.TabIndex = 0;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // ctrlDriverLicenseInfoWithFilter
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            Controls.Add(gbFilters);
            Controls.Add(ctrlDriverLicenseInfo1);
            Name = "ctrlDriverLicenseInfoWithFilter";
            Size = new Size(858, 339);
            gbFilters.ResumeLayout(false);
            gbFilters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ctrlDriverLicenseInfo ctrlDriverLicenseInfo1;
        private GroupBox gbFilters;
        private TextBox txtLicenseID;
        private Label label3;
        private Button btFind;
        private ErrorProvider errorProvider1;
    }
}
