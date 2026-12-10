
using DVLD_Desktop_Net8.License.Local_Licenses;
using DVLD_Desktop_Net8.License.Services;
using DVLD_Desktop_Net8.Local_Driving_License_Application.Services;
using DVLDShared.DTOs.LocalDrivingLicenseApplications;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Local_Driving_License_Application.NewFolder
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {
        private readonly LocalDrivingLicenseApplicationService _localService = new LocalDrivingLicenseApplicationService();
        private readonly LicenseService _licenseService = new LicenseService();

        private int _licenseID = -1;

        public int LocalDrivingLicenseApplicationID { get; private set; } = -1;

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
            ResetData();

            llShowLicenceInfo.Click += llShowLicenceInfo_Click;
        }

        public async Task<bool> LoadData(int localApplicationID)
        {
            ResetData();
            if (localApplicationID <= 0) return false;

            try
            {
                GetOneLocalDrivingLicenseApplicationDTO? localApplication =
                    await _localService.GetOneLocalDrivingLicenseApplicationsAsync(localApplicationID);

                if (localApplication == null)
                {
                    MessageBox.Show("Local driving license application was not found.",
                        "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                LocalDrivingLicenseApplicationInfoDTO? info =
                    await _localService.GetLocalDrivingLicenseApplicationInfoByIDAsync(localApplicationID);

                if (info == null || info.ApplicationID <= 0)
                {
                    MessageBox.Show("Unable to load the base application ID.",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                await ctrlApplicationBasicInfo2.loadData(info.ApplicationID);

                LocalDrivingLicenseApplicationID = localApplication.LDLAppID;
                lblLocalDrivingLicenseApplicationID.Text = localApplication.LDLAppID.ToString();
                lblAppliedFor.Text = localApplication.DrivingClass;
                lblPassedTests.Text = $"{localApplication.PassedTests}/3";

                if (localApplication.PassedTests >= 3)
                {
                    var license = await _licenseService.GetLicenseInfoByApplicationIDAsync(info.ApplicationID);

                    if (license != null)
                    {
                        _licenseID = license.LicenseId;
                        llShowLicenceInfo.Visible = true;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public void ResetData()
        {
            LocalDrivingLicenseApplicationID = -1;
            _licenseID = -1;

            lblLocalDrivingLicenseApplicationID.Text = "[???]";
            lblAppliedFor.Text = "[???]";
            lblPassedTests.Text = "0/3";
            llShowLicenceInfo.Visible = false;
        }


        private void llShowLicenceInfo_Click(object? sender, EventArgs e)
        {
            if (_licenseID <= 0) return;

            using var form = new fmShowLicenseInfo(_licenseID);
            form.ShowDialog(this);
        }


        private void groupBox2_Enter(object sender, EventArgs e)
        {
        }

        private void ctrlApplicationBasicInfo2_Load(object sender, EventArgs e)
        {
        }
    }
}
