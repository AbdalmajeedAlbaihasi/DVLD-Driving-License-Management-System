namespace DVLD_Desktop_Net8
{
    partial class fmAddNewPerson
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
            label1 = new Label();
            label3 = new Label();
            labelPersonID = new Label();
            ucAddUpdatePerson1 = new ucAddUpdatePerson();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Red;
            label1.Location = new Point(257, 9);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(186, 25);
            label1.TabIndex = 3;
            label1.Text = "Add New Person";
            label1.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(2, 26);
            label3.Name = "label3";
            label3.Size = new Size(91, 21);
            label3.TabIndex = 5;
            label3.Text = "Person ID :";
            // 
            // labelPersonID
            // 
            labelPersonID.AutoSize = true;
            labelPersonID.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            labelPersonID.Location = new Point(99, 26);
            labelPersonID.Name = "labelPersonID";
            labelPersonID.Size = new Size(38, 21);
            labelPersonID.TabIndex = 6;
            labelPersonID.Text = "N/A";
            labelPersonID.Click += label4_Click;
            // 
            // ucAddUpdatePerson1
            // 
            ucAddUpdatePerson1.BackColor = Color.White;
            ucAddUpdatePerson1.Location = new Point(3, 52);
            ucAddUpdatePerson1.Margin = new Padding(4, 3, 4, 3);
            ucAddUpdatePerson1.Name = "ucAddUpdatePerson1";
            ucAddUpdatePerson1.Size = new Size(682, 270);
            ucAddUpdatePerson1.TabIndex = 7;
            ucAddUpdatePerson1.Load += ucAddUpdatePerson1_Load;
            // 
            // fmAddNewPerson
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(698, 334);
            Controls.Add(ucAddUpdatePerson1);
            Controls.Add(labelPersonID);
            Controls.Add(label3);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(4, 3, 4, 3);
            Name = "fmAddNewPerson";
            Text = "Add New Person";
            Load += fmAddNewPerson_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        //private ucAddUpdatePerson ucAddPeople1;
        private System.Windows.Forms.Label label1;
        private Label label3;
        private Label labelPersonID;
        private ucAddUpdatePerson ucAddUpdatePerson;
        private ucAddUpdatePerson ucAddUpdatePerson1;
    }
}