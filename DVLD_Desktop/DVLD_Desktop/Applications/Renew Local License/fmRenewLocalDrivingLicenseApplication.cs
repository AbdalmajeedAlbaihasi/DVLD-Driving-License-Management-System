
using DVLD_Desktop_Net8.Applications.Renew_Local_License.Services;
using DVLD_Desktop_Net8.Drivers.Services;
using DVLD_Desktop_Net8.License;
using DVLD_Desktop_Net8.License.Local_Licenses;
using DVLDShared.DTOs.LicenseRenewal;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Applications.Renew_Local_License
{
    public partial class fmRenewLocalDrivingLicenseApplication : Form
    {
        private readonly LicenseRenewalService _renewalService = new LicenseRenewalService();
        private readonly DriverService _driverService = new DriverService();
        private readonly int _initialLicenseID;

        private RenewLicensePreviewDTO? _preview;
        private int _selectionVersion;
        private int _renewedLicenseID = -1;
        private bool _isRenewing;

        public int RenewedLicenseID => _renewedLicenseID;

        public fmRenewLocalDrivingLicenseApplication()
        {
            InitializeComponent();

            Load += fmRenewLocalDrivingLicenseApplication_Load;
            btRenewLicense.Click += btRenewLicense_Click;
            btClose.Click += btClose_Click;
            llShowLicenseInfo.Click += llShowLicenseInfo_Click;
            llShowLicenseHistory.Click += llShowLicenseHistory_Click;
            ctrlDriverLicenseInfoWithFilter1.LicenseSelected += ctrlDriverLicenseInfoWithFilter1_LicenseSelected;
        }

        public fmRenewLocalDrivingLicenseApplication(int licenseID) : this()
        {
            _initialLicenseID = licenseID;
        }

        private async void fmRenewLocalDrivingLicenseApplication_Load(object? sender, EventArgs e)
        {
            ResetApplicationInfo();
            txtNotes.MaxLength = 500;

            if (_initialLicenseID <= 0) return;

            try
            {
                await ctrlDriverLicenseInfoWithFilter1.LoadData(_initialLicenseID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ResetApplicationInfo()
        {
            _preview = null;
            _renewedLicenseID = -1;

            lblApplicationID.Text = "[????]";
            lblRenewedLicenseID.Text = "[????]";
            lblOldLicenseID.Text = "[????]";
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblIssueDate.Text = "[??/??/????]";
            lblExpirationDate.Text = "[??/??/????]";
            lblApplicationFees.Text = "0.00";
            lblLicenseFees.Text = "0.00";
            lblTotalFees.Text = "0.00";
            lblCreatedByUser.Text = CurrentUser.UserName ?? "[????]";

            btRenewLicense.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
        }

        private async void ctrlDriverLicenseInfoWithFilter1_LicenseSelected(object? sender, EventArgs e)
        {
            if (_isRenewing || _renewedLicenseID > 0) return;

            int requestVersion = ++_selectionVersion;
            int licenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;

            ResetApplicationInfo();

            if (licenseID <= 0) return;

            lblOldLicenseID.Text = licenseID.ToString();
            UseWaitCursor = true;

            try
            {
                var preview = await _renewalService.GetRenewalPreviewAsync(licenseID);

                if (IsDisposed || requestVersion != _selectionVersion) return;
                if (licenseID != ctrlDriverLicenseInfoWithFilter1.LicenseID) return;

                if (preview == null)
                {
                    ShowWarning(string.IsNullOrWhiteSpace(_renewalService.LastError)
                        ? "Unable to load license renewal information."
                        : _renewalService.LastError);
                    return;
                }

                _preview = preview;

                lblOldLicenseID.Text = preview.OldLicenseId.ToString();
                lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                lblIssueDate.Text = preview.NewIssueDate.ToString("dd/MM/yyyy");
                lblExpirationDate.Text = preview.NewExpirationDate.ToString("dd/MM/yyyy");
                lblApplicationFees.Text = preview.ApplicationFees.ToString("0.00");
                lblLicenseFees.Text = preview.LicenseFees.ToString("0.00");
                lblTotalFees.Text = preview.TotalFees.ToString("0.00");

                llShowLicenseHistory.Enabled = preview.DriverId > 0;

                if (!preview.CanRenew)
                {
                    ShowWarning(preview.Message);
                    return;
                }

                if ((CurrentUser.UserId ?? 0) <= 0)
                {
                    ShowWarning("No logged-in user was found.");
                    return;
                }

                btRenewLicense.Enabled = true;
            }
            catch (Exception ex)
            {
                if (!IsDisposed && requestVersion == _selectionVersion)
                    MessageBox.Show(
                        $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                        "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && requestVersion == _selectionVersion)
                    UseWaitCursor = false;
            }
        }

        private async void btRenewLicense_Click(object? sender, EventArgs e)
        {
            if (_isRenewing || _renewedLicenseID > 0 || _preview?.CanRenew != true) return;

            int licenseID = _preview.OldLicenseId;
            int userID = CurrentUser.UserId ?? 0;

            if (licenseID <= 0 || userID <= 0)
            {
                ShowWarning("Invalid license or current user.");
                return;
            }

            if (ctrlDriverLicenseInfoWithFilter1.LicenseID != licenseID)
            {
                ShowWarning("Please select a valid license again.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to renew License [{licenseID}]?",
                "Confirm License Renewal", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes) return;

            _isRenewing = true;
            btRenewLicense.Enabled = false;
            btClose.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(false);
            UseWaitCursor = true;

            try
            {
                var result = await _renewalService.RenewLicenseAsync(licenseID, userID, txtNotes.Text);

                if (result?.Success != true || result.NewLicenseId <= 0)
                {
                    string message = !string.IsNullOrWhiteSpace(result?.Message)
                        ? result.Message
                        : _renewalService.LastError;

                    ShowWarning(string.IsNullOrWhiteSpace(message) ? "Unable to renew driving license." : message);
                    return;
                }

                _renewedLicenseID = result.NewLicenseId;

                lblApplicationID.Text = result.ApplicationId.ToString();
                lblOldLicenseID.Text = result.OldLicenseId.ToString();
                lblRenewedLicenseID.Text = result.NewLicenseId.ToString();
                lblApplicationFees.Text = result.ApplicationFees.ToString("0.00");
                lblLicenseFees.Text = result.LicenseFees.ToString("0.00");
                lblTotalFees.Text = result.TotalFees.ToString("0.00");

                llShowLicenseInfo.Enabled = true;
                llShowLicenseHistory.Enabled = true;

                MessageBox.Show(
                    $"The driving license has been renewed successfully.\n\nNew License ID: {_renewedLicenseID}",
                    "Driving License Renewed", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isRenewing = false;

                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btClose.Enabled = true;
                    btRenewLicense.Enabled = false;

                    if (_renewedLicenseID <= 0)
                    {
                        ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(true);
                        btRenewLicense.Enabled = _preview?.CanRenew == true
                            && ctrlDriverLicenseInfoWithFilter1.LicenseID == licenseID;
                    }
                }
            }
        }

        private void llShowLicenseInfo_Click(object? sender, EventArgs e)
        {
            if (_renewedLicenseID <= 0) return;

            using var form = new fmShowLicenseInfo(_renewedLicenseID);
            form.ShowDialog(this);
        }

        private async void llShowLicenseHistory_Click(object? sender, EventArgs e)
        {
            if (_preview == null || _preview.DriverId <= 0) return;

            llShowLicenseHistory.Enabled = false;

            try
            {
                var driver = await _driverService.GetDriverByIDAsync(_preview.DriverId);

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
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    llShowLicenseHistory.Enabled = _preview?.DriverId > 0;
            }
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Renew Driving License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btClose_Click(object? sender, EventArgs e)
        {
            if (_renewedLicenseID > 0)
                DialogResult = DialogResult.OK;

            Close();
        }

        private void btRenewLicense_Click_1(object sender, EventArgs e)
        {

        }
    }
}
