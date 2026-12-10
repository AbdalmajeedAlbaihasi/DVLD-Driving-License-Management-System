
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.License.Local_Licenses.Controls
{
    public partial class ctrlDriverLicenseInfoWithFilter : UserControl
    {
        public int LicenseID => ctrlDriverLicenseInfo1.LicenseID;
        public int DriverID => ctrlDriverLicenseInfo1.DriverID;

        public event EventHandler? LicenseSelected;

        public ctrlDriverLicenseInfoWithFilter()
        {
            InitializeComponent();

            btFind.Click += btFind_Click;
            txtLicenseID.KeyDown += txtLicenseID_KeyDown;
        }

        public async Task<bool> LoadData(int licenseID)
        {
            ResetData();

            if (licenseID <= 0) return false;

            txtLicenseID.Text = licenseID.ToString();
            return await FindLicenseAsync();
        }

        private async Task<bool> FindLicenseAsync()
        {
            errorProvider1.SetError(txtLicenseID, string.Empty);

            if (!int.TryParse(txtLicenseID.Text.Trim(), out int licenseID) || licenseID <= 0)
            {
                ctrlDriverLicenseInfo1.ResetData();
                errorProvider1.SetError(txtLicenseID, "Please enter a valid License ID.");
                txtLicenseID.Focus();
                return false;
            }

            btFind.Enabled = false;
            UseWaitCursor = true;

            try
            {
                bool loaded = await ctrlDriverLicenseInfo1.LoadData(licenseID);

                if (loaded)
                    LicenseSelected?.Invoke(this, EventArgs.Empty);

                return loaded;
            }
            catch (Exception ex)
            {
                ctrlDriverLicenseInfo1.ResetData();
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error); return false;
            }
            finally
            {
                if (!IsDisposed)
                {
                    btFind.Enabled = true;
                    UseWaitCursor = false;
                }
            }
        }

        public void SetFilterEnabled(bool enabled)
        {
            gbFilters.Enabled = enabled;
        }

        public void ResetData()
        {
            txtLicenseID.Clear();
            errorProvider1.Clear();
            ctrlDriverLicenseInfo1.ResetData();
        }

        private async void btFind_Click(object? sender, EventArgs e)
        {
            await FindLicenseAsync();
        }

        private async void txtLicenseID_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            await FindLicenseAsync();
        }
    }
}
