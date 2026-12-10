
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Local_Driving_License_Application
{
    public partial class fmLocalDrivingLicenseApplicationInfo : Form
    {
        private readonly int _localDrivingLicenseApplicationId;

        public fmLocalDrivingLicenseApplicationInfo()
        {
            InitializeComponent();

            Load += fmLocalDrivingLicenseApplicationInfo_Load;
            btnClose.Click += btnClose_Click;
        }

        public fmLocalDrivingLicenseApplicationInfo(int localDrivingLicenseApplicationId)
            : this()
        {
            _localDrivingLicenseApplicationId = localDrivingLicenseApplicationId;
        }

        private async void fmLocalDrivingLicenseApplicationInfo_Load(object? sender, EventArgs e)
        {
            if (_localDrivingLicenseApplicationId <= 0)
            {
                MessageBox.Show(
                    "Invalid Local Driving License Application ID.",
                    "Invalid ID",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            btnClose.Enabled = false;
            UseWaitCursor = true;

            try
            {
                bool loaded = await ctrlDrivingLicenseApplicationInfo1
                    .LoadData(_localDrivingLicenseApplicationId);

                if (!loaded)
                {
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load application details.\n\nDetails: {ex.Message}",
                    "Application Details Loading Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                Close();
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btnClose.Enabled = true;
                }
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ctrlDrivingLicenseApplicationInfo1_Load(object sender, EventArgs e)
        {
        }

    }
}
