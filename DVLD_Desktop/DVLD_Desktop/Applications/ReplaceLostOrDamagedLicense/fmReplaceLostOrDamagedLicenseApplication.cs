
using DVLD_Desktop_Net8.Applications.ReplaceLostOrDamagedLicense.Services;
using DVLD_Desktop_Net8.Drivers.Services;
using DVLD_Desktop_Net8.License;
using DVLD_Desktop_Net8.License.Local_Licenses;
using DVLDShared.DTOs.LicenseReplacement;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Applications.ReplaceLostOrDamagedLicense
{
    public partial class fmReplaceLostOrDamagedLicenseApplication : Form
    {
        private readonly LicenseReplacementService _replacementService = new LicenseReplacementService();
        private readonly DriverService _driverService = new DriverService();
        private readonly int _initialLicenseID;

        private ReplaceLicensePreviewDTO? _preview;
        private int _previewVersion;
        private int _replacedLicenseID = -1;
        private bool _isIssuing;

        public int ReplacedLicenseID => _replacedLicenseID;

        private byte SelectedIssueReason
        {
            get
            {
                if (rbDamagedLicense.Checked) return 3;
                if (rbLostLicense.Checked) return 4;
                return 0;
            }
        }

        public fmReplaceLostOrDamagedLicenseApplication()
        {
            InitializeComponent();

            rbDamagedLicense.Checked = true;

            Load += fmReplaceLostOrDamagedLicenseApplication_Load;
            FormClosing += fmReplaceLostOrDamagedLicenseApplication_FormClosing;

            btIssueReplacement.Click += btIssueReplacement_Click;
            btClose.Click += btClose_Click;

            rbDamagedLicense.CheckedChanged += ReplacementReason_CheckedChanged;
            rbLostLicense.CheckedChanged += ReplacementReason_CheckedChanged;

            llShowLicenseInfo.Click += llShowLicenseInfo_Click;
            llShowLicenseHistory.Click += llShowLicenseHistory_Click;

            ctrlDriverLicenseInfoWithFilter1.LicenseSelected += ctrlDriverLicenseInfoWithFilter1_LicenseSelected;
        }

        public fmReplaceLostOrDamagedLicenseApplication(int licenseID) : this()
        {
            _initialLicenseID = licenseID;
        }

        private async void fmReplaceLostOrDamagedLicenseApplication_Load(object? sender, EventArgs e)
        {
            ResetApplicationInfo();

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
            _replacedLicenseID = -1;
            _previewVersion++;

            lblApplicationID.Text = "[????]";
            lblRreplacedLicenseID.Text = "[????]";
            lblOldLicenseID.Text = "[????]";
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblApplicationFees.Text = "0.00";
            lblCreatedByUser.Text = CurrentUser.UserName ?? "[????]";

            btIssueReplacement.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
        }

        private void ResetPreviewData()
        {
            _preview = null;

            lblOldLicenseID.Text = "[????]";
            lblApplicationID.Text = "[????]";
            lblRreplacedLicenseID.Text = "[????]";
            lblApplicationFees.Text = "0.00";
            lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

            btIssueReplacement.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
        }

        private async void ctrlDriverLicenseInfoWithFilter1_LicenseSelected(object? sender, EventArgs e)
        {
            if (_isIssuing || _replacedLicenseID > 0) return;

            await LoadReplacementPreviewAsync();
        }

        private async void ReplacementReason_CheckedChanged(object? sender, EventArgs e)
        {
            if (sender is RadioButton radioButton && !radioButton.Checked) return;
            if (_isIssuing || _replacedLicenseID > 0) return;

            await LoadReplacementPreviewAsync();
        }

        private async Task LoadReplacementPreviewAsync()
        {
            int currentRequest = ++_previewVersion;
            int licenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;
            byte issueReason = SelectedIssueReason;

            ResetPreviewData();

            if (licenseID <= 0 || (issueReason != 3 && issueReason != 4))
                return;

            lblOldLicenseID.Text = licenseID.ToString();
            UseWaitCursor = true;

            try
            {
                var preview = await _replacementService.GetReplacementPreviewAsync(licenseID, issueReason);

                if (IsDisposed || currentRequest != _previewVersion) return;
                if (ctrlDriverLicenseInfoWithFilter1.LicenseID != licenseID || SelectedIssueReason != issueReason) return;

                if (preview == null)
                {
                    ShowWarning(string.IsNullOrWhiteSpace(_replacementService.LastError)
                        ? "Unable to load license replacement information."
                        : _replacementService.LastError);
                    return;
                }

                if (preview.OldLicenseId != licenseID || preview.IssueReason != issueReason)
                {
                    ShowWarning("The replacement preview does not match the selected license.");
                    return;
                }

                _preview = preview;

                lblOldLicenseID.Text = preview.OldLicenseId.ToString();
                lblApplicationFees.Text = preview.ApplicationFees.ToString("0.00");
                lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
                lblCreatedByUser.Text = CurrentUser.UserName ?? "[????]";

                llShowLicenseHistory.Enabled = preview.DriverId > 0;

                if (!preview.CanReplace)
                {
                    ShowWarning(preview.Message);
                    return;
                }

                if ((CurrentUser.UserId ?? 0) <= 0)
                {
                    ShowWarning("No logged-in user was found.");
                    return;
                }

                btIssueReplacement.Enabled = true;
            }
            catch (Exception ex)
            {
                if (!IsDisposed && currentRequest == _previewVersion)
                    MessageBox.Show(
                        $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                        "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed && currentRequest == _previewVersion)
                    UseWaitCursor = false;
            }
        }

        private async void btIssueReplacement_Click(object? sender, EventArgs e)
        {
            if (_isIssuing || _replacedLicenseID > 0 || _preview?.CanReplace != true)
                return;

            int oldLicenseID = _preview.OldLicenseId;
            byte issueReason = SelectedIssueReason;
            int userID = CurrentUser.UserId ?? 0;

            if (oldLicenseID <= 0 || userID <= 0)
            {
                ShowWarning("Invalid license or current user.");
                return;
            }

            if (_preview.IssueReason != issueReason || ctrlDriverLicenseInfoWithFilter1.LicenseID != oldLicenseID)
            {
                ShowWarning("Please select a valid license and replacement reason.");
                return;
            }

            string reasonText = issueReason == 3 ? "Damaged" : "Lost";

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to issue a replacement for {reasonText.ToLower()} License [{oldLicenseID}]?",
                "Confirm License Replacement", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes) return;

            _isIssuing = true;
            _previewVersion++;

            btIssueReplacement.Enabled = false;
            btClose.Enabled = false;
            rbDamagedLicense.Enabled = false;
            rbLostLicense.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(false);
            UseWaitCursor = true;

            try
            {
                var result = await _replacementService.ReplaceLicenseAsync(oldLicenseID, issueReason, userID);

                if (result?.Success != true || result.NewLicenseId <= 0)
                {
                    string message = !string.IsNullOrWhiteSpace(result?.Message)
                        ? result.Message
                        : _replacementService.LastError;

                    ShowWarning(string.IsNullOrWhiteSpace(message) ? "Unable to replace driving license." : message);

                    _preview = null;
                    llShowLicenseHistory.Enabled = false;
                    return;
                }

                _replacedLicenseID = result.NewLicenseId;

                lblApplicationID.Text = result.ApplicationId.ToString();
                lblOldLicenseID.Text = result.OldLicenseId.ToString();
                lblRreplacedLicenseID.Text = result.NewLicenseId.ToString();
                lblApplicationFees.Text = result.ApplicationFees.ToString("0.00");
                lblApplicationDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

                llShowLicenseInfo.Enabled = true;
                llShowLicenseHistory.Enabled = _preview?.DriverId > 0;

                MessageBox.Show(
                    $"The driving license has been replaced successfully.\n\nNew License ID: {_replacedLicenseID}",
                    "Driving License Replaced", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _preview = null;
                llShowLicenseHistory.Enabled = false;
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isIssuing = false;

                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btClose.Enabled = true;

                    if (_replacedLicenseID <= 0)
                    {
                        rbDamagedLicense.Enabled = true;
                        rbLostLicense.Enabled = true;
                        ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(true);
                    }
                }
            }
        }

        private void llShowLicenseInfo_Click(object? sender, EventArgs e)
        {
            if (_replacedLicenseID <= 0) return;

            using var form = new fmShowLicenseInfo(_replacedLicenseID);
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
            MessageBox.Show(message, "License Replacement", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btClose_Click(object? sender, EventArgs e)
        {
            if (_replacedLicenseID > 0)
                DialogResult = DialogResult.OK;

            Close();
        }

        private void fmReplaceLostOrDamagedLicenseApplication_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_isIssuing)
            {
                e.Cancel = true;
                return;
            }

            if (_replacedLicenseID > 0)
                DialogResult = DialogResult.OK;
        }
    }
}
