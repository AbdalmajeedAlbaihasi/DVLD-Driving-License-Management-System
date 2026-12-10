
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.License.Local_Licenses
{
    public partial class fmShowLicenseInfo : Form
    {
        private readonly int _licenseID;

        public fmShowLicenseInfo()
        {
            InitializeComponent();

            Load += fmShowLicenseInfo_Load;
            btClose.Click += btClose_Click;
        }

        public fmShowLicenseInfo(int licenseID) : this()
        {
            _licenseID = licenseID;
        }

        private async void fmShowLicenseInfo_Load(object? sender, EventArgs e)
        {
            if (_licenseID <= 0)
            {
                MessageBox.Show("Invalid License ID.", "Invalid License ID",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            btClose.Enabled = false;
            UseWaitCursor = true;

            try
            {
                bool loaded = await ctrlDriverLicenseInfo1.LoadData(_licenseID);

                if (!loaded)
                {
                    Close();
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load license information.\n\nDetails: {ex.Message}",
                    "License Information Loading Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
            finally
            {
                if (!IsDisposed)
                {
                    btClose.Enabled = true;
                    UseWaitCursor = false;
                }
            }
        }

        private void btClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
