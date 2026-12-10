
using System;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.License.International_Licenses
{
    public partial class fmShowInternationalLicenseInfo : Form
    {
        private readonly int _internationalLicenseID;

        public fmShowInternationalLicenseInfo()
        {
            InitializeComponent();

            Load += fmShowInternationalLicenseInfo_Load;
            btClose.Click += btClose_Click;
        }

        public fmShowInternationalLicenseInfo(int internationalLicenseID) : this()
        {
            _internationalLicenseID = internationalLicenseID;
        }

        private async void fmShowInternationalLicenseInfo_Load(object? sender, EventArgs e)
        {
            if (_internationalLicenseID <= 0)
            {
                MessageBox.Show("Invalid International License ID.", "Invalid International License ID",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            btClose.Enabled = false;
            UseWaitCursor = true;

            try
            {
                bool loaded = await ctrlDriverInternationalLicenseInfo1.LoadData(_internationalLicenseID);
                if (!loaded) Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load international license information.\n\nDetails: {ex.Message}",
                    "International License Loading Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btClose.Enabled = true;
                }
            }
        }

        private void btClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
