
using DVLD_Desktop_Net8.Application.Services;
using DVLD_Desktop_Net8.Applications.International_License.Services;
using DVLD_Desktop_Net8.Drivers.Services;
using DVLD_Desktop_Net8.License;
using DVLD_Desktop_Net8.License.International_Licenses;
using DVLD_Desktop_Net8.License.Services;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Applications.International_License
{
    public partial class fmNewInternationalLicenseApplication : Form
    {
        private readonly InternationalLicenseService _internationalService = new InternationalLicenseService();
        private readonly LicenseService _localLicenseService = new LicenseService();
        private readonly DriverService _driverService = new DriverService();
        private readonly ManageApplicationTypesService _applicationTypesService = new ManageApplicationTypesService();

        private readonly int _initialLocalLicenseID;

        private int _selectedLocalLicenseID = -1;
        private int _selectedDriverID = -1;
        private int _selectionVersion;
        private bool _feesLoaded;
        private bool _readyToIssue;
        private bool _isIssuing;

        public int IssuedInternationalLicenseID { get; private set; } = -1;

        public fmNewInternationalLicenseApplication()
        {
            InitializeComponent();

            Load += fmNewInternationalLicenseApplication_Load;
            btIssueLicense.Click += btIssueLicense_Click;
            btClose.Click += btClose_Click;

            llShowLicenseInfo.Click += llShowLicenseInfo_Click;
            llShowLicenseHistory.Click += llShowLicenseHistory_Click;
            ctrlDriverLicenseInfoWithFilter1.LicenseSelected += ctrlDriverLicenseInfoWithFilter1_LicenseSelected;
        }

        public fmNewInternationalLicenseApplication(int localLicenseID) : this()
        {
            _initialLocalLicenseID = localLicenseID;
        }

        private async void fmNewInternationalLicenseApplication_Load(object? sender, EventArgs e)
        {
            ResetApplicationInfo();
            UseWaitCursor = true;

            try
            {
                var feesResult = await _applicationTypesService.GetApplicationTypeFeesById(6);

                if (feesResult == null || !feesResult.Success)
                {
                    MessageBox.Show(feesResult?.Message ?? "Failed to retrieve the international license fees. Please try again.",
                                    "International License Fees Loading Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _feesLoaded = true;
                lblFees.Text = feesResult.Fees.ToString("0.00");
                lblCreatedByUser.Text = CurrentUser.UserName ?? "[????]";

                if (_initialLocalLicenseID > 0)
                    await ctrlDriverLicenseInfoWithFilter1.LoadData(_initialLocalLicenseID);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) UseWaitCursor = false;
            }
        }

        private void ResetApplicationInfo()
        {
            _readyToIssue = false;
            _selectedLocalLicenseID = -1;
            _selectedDriverID = -1;
            IssuedInternationalLicenseID = -1;

            lblApplicationID.Text = "[????]";
            lblInternationalLicenseID.Text = "[????]";
            lblLocalLicenseID.Text = "[????]";
            lblCreatedByUser.Text = CurrentUser.UserName ?? "[????]";
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblIssueDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblExpirationDate.Text = DateTime.Now.AddYears(1).ToString("dd/MM/yyyy");
            lblFees.Text = "[????]";

            btIssueLicense.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
        }

        private async void ctrlDriverLicenseInfoWithFilter1_LicenseSelected(object? sender, EventArgs e)
        {
            if (_isIssuing || IssuedInternationalLicenseID > 0) return;

            int requestVersion = ++_selectionVersion;
            int licenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;

            _readyToIssue = false;
            btIssueLicense.Enabled = false;
            _selectedLocalLicenseID = -1;
            _selectedDriverID = -1;
            lblLocalLicenseID.Text = "[????]";
            llShowLicenseHistory.Enabled = false;

            if (licenseID <= 0 || !_feesLoaded) return;

            UseWaitCursor = true;

            try
            {
                var license = await _localLicenseService.GetLicenseInfoByIDAsync(licenseID);
                if (IsDisposed || requestVersion != _selectionVersion) return;

                if (license == null)
                {
                    ShowWarning("Local driving license was not found.");
                    return;
                }

                _selectedLocalLicenseID = license.LicenseId;
                _selectedDriverID = license.DriverId;
                lblLocalLicenseID.Text = license.LicenseId.ToString();
                llShowLicenseHistory.Enabled = _selectedDriverID > 0;

                if (license.LicenseClass != 3)
                {
                    ShowWarning("International licenses require a Class 3 local driving license.");
                    return;
                }

                if (!license.IsActive || license.IssueDate > DateTime.Now || license.ExpirationDate <= DateTime.Now)
                {
                    ShowWarning("The selected local driving license is not valid.");
                    return;
                }

                bool? isDetained = await _localLicenseService.IsLicenseDetainedAsync(licenseID);
                if (IsDisposed || requestVersion != _selectionVersion) return;

                if (isDetained == null)
                {
                    ShowWarning("Unable to verify whether the local license is detained.");
                    return;
                }

                if (isDetained.Value)
                {
                    ShowWarning("The selected local driving license is detained.");
                    return;
                }

                int activeID = await _internationalService.GetActiveLicenseIDByDriverIDAsync(license.DriverId);
                if (IsDisposed || requestVersion != _selectionVersion) return;

                if (activeID == -2)
                {
                    ShowWarning(_internationalService.LastError);
                    return;
                }

                if (activeID > 0)
                {
                    ShowWarning($"The driver already has an active international license (ID: {activeID}).");
                    return;
                }

                if ((CurrentUser.UserId ?? 0) <= 0)
                {
                    ShowWarning("No logged-in user was found.");
                    return;
                }

                _readyToIssue = true;
                btIssueLicense.Enabled = true;
            }
            catch (Exception ex)
            {
                if (!IsDisposed && requestVersion == _selectionVersion)
                    MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && requestVersion == _selectionVersion)
                    UseWaitCursor = false;
            }
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(string.IsNullOrWhiteSpace(message) ? "Unable to validate the selected license. Please verify the license information and try again." : message,
                             "International License Validation Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private async void btIssueLicense_Click(object? sender, EventArgs e)
        {
            if (!_readyToIssue || _isIssuing || _selectedLocalLicenseID <= 0) return;
            if (ctrlDriverLicenseInfoWithFilter1.LicenseID != _selectedLocalLicenseID) return;

            int userID = CurrentUser.UserId ?? 0;

            if (userID <= 0)
            {
                ShowWarning("No logged-in user was found.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
         $"Are you sure you want to issue an international driving license using Local License ID {_selectedLocalLicenseID}?",
         "Confirm International License Issuance",
         MessageBoxButtons.YesNo, MessageBoxIcon.Question,
         MessageBoxDefaultButton.Button2);
            if (confirmation != DialogResult.Yes) return;

            _isIssuing = true;
            btIssueLicense.Enabled = false;
            btClose.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(false);
            UseWaitCursor = true;

            try
            {
                var result = await _internationalService.IssueAsync(_selectedLocalLicenseID, userID);

                if (result?.Success != true || result.ID <= 0)
                {
                    string error = result?.Message ?? _internationalService.LastError;
                    MessageBox.Show(
                                string.IsNullOrWhiteSpace(error)
                                    ? "Failed to issue the international driving license. Please try again."
                                    : error,
                                "International License Issuance Failed",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                    return;
                }

                IssuedInternationalLicenseID = result.ID;
                _readyToIssue = false;

                lblInternationalLicenseID.Text = result.ID.ToString();
                llShowLicenseInfo.Enabled = true;

                var issuedLicense = await _internationalService.GetByIDAsync(result.ID);

                if (issuedLicense != null)
                {
                    lblApplicationID.Text = issuedLicense.ApplicationId.ToString();
                    lblLocalLicenseID.Text = issuedLicense.IssuedUsingLocalLicenseId.ToString();
                    lblIssueDate.Text = issuedLicense.IssueDate.ToString("dd/MM/yyyy");
                    lblApplicationDate.Text = issuedLicense.IssueDate.ToString("dd/MM/yyyy");
                    lblExpirationDate.Text = issuedLicense.ExpirationDate.ToString("dd/MM/yyyy");
                    lblFees.Text = issuedLicense.PaidFees.ToString("0.00");
                }

                MessageBox.Show(
                            $"The international driving license has been issued successfully.\n\nInternational License ID: {result.ID}",
                            "International License Issued",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isIssuing = false;

                if (!IsDisposed)
                {
                    btClose.Enabled = true;
                    btIssueLicense.Enabled = _readyToIssue;
                    UseWaitCursor = false;

                    if (IssuedInternationalLicenseID <= 0)
                        ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(true);
                }
            }
        }

        private void llShowLicenseInfo_Click(object? sender, EventArgs e)
        {
            if (IssuedInternationalLicenseID <= 0) return;

            using var form = new fmShowInternationalLicenseInfo(IssuedInternationalLicenseID);
            form.ShowDialog(this);
        }

        private async void llShowLicenseHistory_Click(object? sender, EventArgs e)
        {
            if (_selectedDriverID <= 0) return;

            llShowLicenseHistory.Enabled = false;

            try
            {
                var driver = await _driverService.GetDriverByIDAsync(_selectedDriverID);

                if (driver == null)
                {
                    ShowWarning("Driver information was not found.");
                    return;
                }

                using var form = new fmShowPersonLicenseHistory(driver.PersonId);
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    llShowLicenseHistory.Enabled = _selectedDriverID > 0;
            }
        }

        private void btClose_Click(object? sender, EventArgs e)
        {
            if (IssuedInternationalLicenseID > 0)
                DialogResult = DialogResult.OK;

            Close();
        }

        private void ctrlDriverLicenseInfoWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
