
using DVLD_Desktop_Net8.License.Services;
using DVLD_Desktop_Net8.Local_Driving_License_Application.Services;
using DVLDShared.DTOs.Licenses;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.License.Local_Licenses
{
    public partial class fmIssueDriverLicenseFirstTime : Form
    {
        private readonly LicenseService _licenseService = new LicenseService();
        private readonly LocalDrivingLicenseApplicationService _localService = new LocalDrivingLicenseApplicationService();

        private readonly int _localApplicationID;
        private bool _isReady;

        public int IssuedLicenseID { get; private set; } = -1;

        public fmIssueDriverLicenseFirstTime()
        {
            InitializeComponent();

            Load += fmIssueDriverLicenseFirstTime_Load;
            btnIssueLicense.Click += btnIssueLicense_Click;
            btClose.Click += btClose_Click;
        }

        public fmIssueDriverLicenseFirstTime(int localApplicationID) : this()
        {
            _localApplicationID = localApplicationID;
        }

        private async void fmIssueDriverLicenseFirstTime_Load(object? sender, EventArgs e)
        {
            btnIssueLicense.Enabled = false;
            txtNotes.MaxLength = 500;
            UseWaitCursor = true;

            try
            {
                if (_localApplicationID <= 0)
                {
                    MessageBox.Show("Invalid Local Driving License Application ID.", "Invalid Application ID",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                bool loaded = await ctrlDrivingLicenseApplicationInfo1.LoadData(_localApplicationID);

                if (!loaded)
                {
                    Close();
                    return;
                }

                var applications = await _localService.GetAllLocalDrivingLicenseApplication();
                var application = applications?.FirstOrDefault(x => x.LDLAppID == _localApplicationID);

                if (application == null)
                {
                    MessageBox.Show("Application was not found.", "Application Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                if (!string.Equals(application.Status, "New", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Only active applications can receive a new license.", "Not Allowed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                if (application.PassedTests < 3)
                {
                    MessageBox.Show("The applicant must pass all three tests before issuing a license.",
                        "Tests Not Completed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                _isReady = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Unable to load application information.\n\nDetails: {ex.Message}",
                    "Application Loading Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btnIssueLicense.Enabled = _isReady;
                }
            }
        }

        private async void btnIssueLicense_Click(object? sender, EventArgs e)
        {
            if (!_isReady) return;

            int currentUserID = DVLD_Desktop_Net8.CurrentUser.UserId ?? 0;

            if (currentUserID <= 0)
            {
                MessageBox.Show("No logged-in user was found.", "User Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Are you sure you want to issue a driving license for this application?",
                "Confirm License Issuance", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes) return;

            btnIssueLicense.Enabled = false;
            btClose.Enabled = false;
            UseWaitCursor = true;

            try
            {
                var dto = new IssueFirstTimeLicenseDTO
                {
                    LocalDrivingLicenseApplicationId = _localApplicationID,
                    CreatedByUserId = currentUserID,
                    Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim()
                };

                var result = await _licenseService.IssueLicenseForTheFirstTimeAsync(dto);

                if (result == null || !result.Success || result.ID <= 0)
                {
                    string error = !string.IsNullOrWhiteSpace(result?.Message)
                        ? result.Message
                        : _licenseService.LastError;

                    if (string.IsNullOrWhiteSpace(error)) error = "Failed to issue the driving license.";

                    MessageBox.Show(error, "Issuance Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                IssuedLicenseID = result.ID;
                _isReady = false;

                MessageBox.Show(
                    $"The driving license has been issued successfully.\n\nLicense ID: {IssuedLicenseID}",
                    "Driving License Issued",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btClose.Enabled = true;
                    btnIssueLicense.Enabled = _isReady;
                }
            }
        }

        private void btClose_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void ctrlDrivingLicenseApplicationInfo1_Load(object sender, EventArgs e)
        {
        }
    }
}
