
using DVLD_Desktop_Net8.License;
using DVLD_Desktop_Net8.License.Detain_License.Services;
using DVLD_Desktop_Net8.License.Local_Licenses;
using DVLDShared.DTOs.DetainedLicenses;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Applications.Rlease_Detained_License
{
    public partial class fmReleaseDetainedLicenseApplication : Form
    {
        private readonly DetainedLicenseService _detainedService = new DetainedLicenseService();
        private readonly int _initialLicenseID;
        private int _expectedDetainID;

        private ReleaseDetainedLicensePreviewDTO? _preview;
        private int _selectedLicenseID = -1;
        private int _personID = -1;
        private int _selectionVersion;
        private int _releasedApplicationID = -1;
        private bool _isReleasing;

        public int ReleasedApplicationID => _releasedApplicationID;

        public fmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();

            Load += fmReleaseDetainedLicenseApplication_Load;
            FormClosing += fmReleaseDetainedLicenseApplication_FormClosing;
            btRelease.Click += btRelease_Click;
            btClose.Click += btClose_Click;
            llShowLicenseInfo.Click += llShowLicenseInfo_Click;
            llShowLicenseHistory.Click += llShowLicenseHistory_Click;
            ctrlDriverLicenseInfoWithFilter1.LicenseSelected += ctrlDriverLicenseInfoWithFilter1_LicenseSelected;
        }

        public fmReleaseDetainedLicenseApplication(int licenseID) : this()
        {
            _initialLicenseID = licenseID;
        }

        public fmReleaseDetainedLicenseApplication(int licenseID, int detainID) : this(licenseID)
        {
            _expectedDetainID = detainID;
        }

        private async void fmReleaseDetainedLicenseApplication_Load(object? sender, EventArgs e)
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
            _selectedLicenseID = -1;
            _personID = -1;
            _releasedApplicationID = -1;

            lblDetainID.Text = "[????]";
            lblLicenseID.Text = "[????]";
            lblDetainDate.Text = "[??/??/????]";
            lblFineFees.Text = "0.00";
            lblApplicationFees.Text = "0.00";
            lblTotalFees.Text = "0.00";
            lblApplicationID.Text = "[????]";
            lblCreatedByUser.Text = CurrentUser.UserName ?? "[????]";

            btRelease.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
        }

        private void ClearPreview()
        {
            _preview = null;

            lblDetainID.Text = "[????]";
            lblDetainDate.Text = "[??/??/????]";
            lblFineFees.Text = "0.00";
            lblApplicationFees.Text = "0.00";
            lblTotalFees.Text = "0.00";
            lblApplicationID.Text = "[????]";

            btRelease.Enabled = false;
        }

        private async void ctrlDriverLicenseInfoWithFilter1_LicenseSelected(object? sender, EventArgs e)
        {
            if (_isReleasing || _releasedApplicationID > 0) return;

            int requestVersion = ++_selectionVersion;
            int licenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;

            ClearPreview();
            _selectedLicenseID = -1;
            _personID = -1;

            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
            lblLicenseID.Text = "[????]";

            if (licenseID <= 0) return;

            UseWaitCursor = true;

            try
            {
                var detained = await _detainedService.GetLastByLicenseIDAsync(licenseID);

                if (IsDisposed || requestVersion != _selectionVersion) return;

                _selectedLicenseID = licenseID;
                lblLicenseID.Text = licenseID.ToString();
                llShowLicenseInfo.Enabled = true;

                if (detained == null)
                {
                    ShowWarning("No detention record was found for this license.");
                    return;
                }

                _personID = detained.PersonId;
                llShowLicenseHistory.Enabled = _personID > 0;

                lblDetainID.Text = detained.DetainId.ToString();
                lblDetainDate.Text = detained.DetainDate.ToString("dd/MM/yyyy");
                lblFineFees.Text = detained.FineFees.ToString("0.00");

                if (_expectedDetainID > 0 && detained.DetainId != _expectedDetainID)
                {
                    ShowWarning("The selected detention record is not the latest record for this license.");
                    return;
                }

                if (detained.IsReleased)
                {
                    ShowWarning("This detained license has already been released.");
                    return;
                }

                var preview = await _detainedService.GetReleasePreviewAsync(detained.DetainId);

                if (IsDisposed || requestVersion != _selectionVersion) return;

                if (preview == null)
                {
                    ShowWarning(_detainedService.LastError);
                    return;
                }

                if (preview.DetainId != detained.DetainId || preview.LicenseId != licenseID)
                {
                    ShowWarning("The release preview does not match the selected license.");
                    return;
                }

                _preview = preview;

                lblDetainID.Text = preview.DetainId.ToString();
                lblDetainDate.Text = preview.DetainDate.ToString("dd/MM/yyyy");
                lblFineFees.Text = preview.FineFees.ToString("0.00");
                lblApplicationFees.Text = preview.ApplicationFees.ToString("0.00");
                lblTotalFees.Text = preview.TotalFees.ToString("0.00");

                if (!preview.CanRelease)
                {
                    ShowWarning(preview.Message);
                    return;
                }

                if ((CurrentUser.UserId ?? 0) <= 0)
                {
                    ShowWarning("No logged-in user was found.");
                    return;
                }

                btRelease.Enabled = true;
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

        private async void btRelease_Click(object? sender, EventArgs e)
        {
            if (_isReleasing || _releasedApplicationID > 0 || _preview?.CanRelease != true) return;

            int licenseID = _selectedLicenseID;
            int detainID = _preview.DetainId;
            int userID = CurrentUser.UserId ?? 0;

            if (licenseID <= 0 || detainID <= 0 || userID <= 0 ||
                ctrlDriverLicenseInfoWithFilter1.LicenseID != licenseID)
            {
                ShowWarning("Invalid detention record or current user.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to release License [{licenseID}] from Detention [{detainID}]?\n\nTotal Fees: {_preview.TotalFees:N2}",
                "Confirm License Release", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes) return;

            _isReleasing = true;
            btRelease.Enabled = false;
            btClose.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(false);
            UseWaitCursor = true;

            try
            {
                var result = await _detainedService.ReleaseAsync(detainID, userID);

                if (result?.Success != true || result.ReleaseApplicationId <= 0)
                {
                    string message = result?.Message ?? _detainedService.LastError;
                    ShowWarning(string.IsNullOrWhiteSpace(message) ? "Unable to release license." : message);

                    _preview = null;
                    return;
                }

                _releasedApplicationID = result.ReleaseApplicationId;

                lblDetainID.Text = result.DetainId.ToString();
                lblApplicationID.Text = result.ReleaseApplicationId.ToString();
                lblFineFees.Text = result.FineFees.ToString("0.00");
                lblApplicationFees.Text = result.ApplicationFees.ToString("0.00");
                lblTotalFees.Text = result.TotalFees.ToString("0.00");

                await ctrlDriverLicenseInfoWithFilter1.LoadData(licenseID);

                MessageBox.Show(
                    $"The detained license has been released successfully.\n\nRelease Application ID: {_releasedApplicationID}",
                    "License Released", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                _preview = null;
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isReleasing = false;

                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btClose.Enabled = true;
                    btRelease.Enabled = false;

                    if (_releasedApplicationID <= 0)
                        ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(true);
                }
            }
        }

        private void llShowLicenseInfo_Click(object? sender, EventArgs e)
        {
            if (_selectedLicenseID <= 0) return;

            using var form = new fmShowLicenseInfo(_selectedLicenseID);
            form.ShowDialog(this);
        }

        private void llShowLicenseHistory_Click(object? sender, EventArgs e)
        {
            if (_personID <= 0) return;

            using var form = new fmShowPersonLicenseHistory(_personID);
            form.ShowDialog(this);
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(string.IsNullOrWhiteSpace(message) ? "Unable to complete the operation." : message,
                "Release Detained License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btClose_Click(object? sender, EventArgs e)
        {
            if (_releasedApplicationID > 0) DialogResult = DialogResult.OK;
            Close();
        }

        private void fmReleaseDetainedLicenseApplication_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_isReleasing)
            {
                e.Cancel = true;
                return;
            }

            if (_releasedApplicationID > 0) DialogResult = DialogResult.OK;
        }

        private void label15_Click(object sender, EventArgs e)
        {
        }
    }
}
