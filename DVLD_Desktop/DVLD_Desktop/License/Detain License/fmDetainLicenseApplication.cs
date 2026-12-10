
using DVLD_Desktop_Net8.Drivers.Services;
using DVLD_Desktop_Net8.License.Detain_License.Services;
using DVLD_Desktop_Net8.License.Local_Licenses;
using DVLD_Desktop_Net8.License.Services;
using System;
using System.Globalization;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.License.Detain_License
{
    public partial class fmDetainLicenseApplication : Form
    {
        private readonly DetainedLicenseService _detainedService = new DetainedLicenseService();
        private readonly LicenseService _licenseService = new LicenseService();
        private readonly DriverService _driverService = new DriverService();
        private readonly int _initialLicenseID;

        private int _selectedLicenseID = -1;
        private int _driverID = -1;
        private int _selectionVersion;
        private int _detainID = -1;
        private bool _canDetain;
        private bool _isDetaining;

        public int DetainID => _detainID;

        public fmDetainLicenseApplication()
        {
            InitializeComponent();

            Load += fmDetainLicenseApplication_Load;
            FormClosing += fmDetainLicenseApplication_FormClosing;
            btDetain.Click += btDetain_Click;
            btClose.Click += btClose_Click;
            txtFineFees.TextChanged += txtFineFees_TextChanged;
            llShowLicenseInfo.Click += llShowLicenseInfo_Click;
            llShowLicenseHistory.Click += llShowLicenseHistory_Click;
            ctrlDriverLicenseInfoWithFilter1.LicenseSelected += ctrlDriverLicenseInfoWithFilter1_LicenseSelected;
        }

        public fmDetainLicenseApplication(int licenseID) : this()
        {
            _initialLicenseID = licenseID;
        }

        private async void fmDetainLicenseApplication_Load(object? sender, EventArgs e)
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
            _canDetain = false;
            _selectedLicenseID = -1;
            _driverID = -1;
            _detainID = -1;

            lblDetainID.Text = "[????]";
            lblLicenseID.Text = "[????]";
            lblDetainDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            lblCreatedByUser.Text = CurrentUser.UserName ?? "[????]";
            txtFineFees.Text = 0m.ToString("0.00", CultureInfo.CurrentCulture);

            btDetain.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;
        }

        private async void ctrlDriverLicenseInfoWithFilter1_LicenseSelected(object? sender, EventArgs e)
        {
            if (_isDetaining || _detainID > 0) return;

            int requestVersion = ++_selectionVersion;
            int licenseID = ctrlDriverLicenseInfoWithFilter1.LicenseID;

            _canDetain = false;
            _selectedLicenseID = -1;
            _driverID = -1;

            lblLicenseID.Text = "[????]";
            btDetain.Enabled = false;
            llShowLicenseInfo.Enabled = false;
            llShowLicenseHistory.Enabled = false;

            if (licenseID <= 0) return;

            UseWaitCursor = true;

            try
            {
                var license = await _licenseService.GetLicenseInfoByIDAsync(licenseID);

                if (IsDisposed || requestVersion != _selectionVersion) return;
                if (license == null)
                {
                    ShowWarning("License was not found.");
                    return;
                }

                _selectedLicenseID = license.LicenseId;
                _driverID = license.DriverId;

                lblLicenseID.Text = license.LicenseId.ToString();
                llShowLicenseInfo.Enabled = true;
                llShowLicenseHistory.Enabled = _driverID > 0;

                if (!license.IsActive)
                {
                    ShowWarning("Only active licenses can be detained.");
                    return;
                }

                bool? isDetained = await _detainedService.IsLicenseDetainedAsync(licenseID);

                if (IsDisposed || requestVersion != _selectionVersion) return;

                if (isDetained == null)
                {
                    ShowWarning(_detainedService.LastError);
                    return;
                }

                if (isDetained.Value)
                {
                    ShowWarning("This license is already detained.");
                    return;
                }

                if ((CurrentUser.UserId ?? 0) <= 0)
                {
                    ShowWarning("No logged-in user was found.");
                    return;
                }

                _canDetain = true;
                UpdateDetainButton();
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

        private bool TryGetFineFees(out decimal fineFees)
        {
            string value = txtFineFees.Text.Trim();
            var style = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;

            bool valid = decimal.TryParse(value, style, CultureInfo.CurrentCulture, out fineFees);

            if (!valid)
                valid = decimal.TryParse(value, style, CultureInfo.InvariantCulture, out fineFees);

            return valid && fineFees >= 0 && fineFees <= 214748.3647m && decimal.Round(fineFees, 4) == fineFees;
        }

        private void UpdateDetainButton()
        {
            bool validFees = TryGetFineFees(out _);

            errorProvider1.SetError(txtFineFees, validFees ? "" : "Enter a valid non-negative fine amount (maximum 4 decimal places).");

            btDetain.Enabled = _canDetain && !_isDetaining && _detainID <= 0
                && _selectedLicenseID > 0 && validFees;
        }

        private void txtFineFees_TextChanged(object? sender, EventArgs e)
        {
            UpdateDetainButton();
        }

        private async void btDetain_Click(object? sender, EventArgs e)
        {
            if (!_canDetain || _isDetaining || _detainID > 0) return;
            if (!TryGetFineFees(out decimal fineFees))
            {
                ShowWarning("Please enter a valid fine amount.");
                return;
            }

            int licenseID = _selectedLicenseID;
            int userID = CurrentUser.UserId ?? 0;

            if (licenseID <= 0 || userID <= 0 || ctrlDriverLicenseInfoWithFilter1.LicenseID != licenseID)
            {
                ShowWarning("Invalid license or current user.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to detain License [{licenseID}] with a fine of {fineFees:N2}?",
                "Confirm License Detention", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes) return;

            _isDetaining = true;
            btDetain.Enabled = false;
            btClose.Enabled = false;
            txtFineFees.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(false);
            UseWaitCursor = true;

            try
            {
                var result = await _detainedService.DetainAsync(licenseID, fineFees, userID);

                if (result?.Success != true || result.ID <= 0)
                {
                    string message = result?.Message ?? _detainedService.LastError;
                    ShowWarning(string.IsNullOrWhiteSpace(message) ? "Unable to detain license." : message);
                    return;
                }

                _detainID = result.ID;
                _canDetain = false;

                lblDetainID.Text = result.ID.ToString();
                lblDetainDate.Text = DateTime.Now.ToString("dd/MM/yyyy");

                await ctrlDriverLicenseInfoWithFilter1.LoadData(licenseID);

                MessageBox.Show(
                    $"The driving license has been detained successfully.\n\nDetention ID: {_detainID}",
                    "License Detained", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isDetaining = false;

                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btClose.Enabled = true;

                    if (_detainID <= 0)
                    {
                        txtFineFees.Enabled = true;
                        ctrlDriverLicenseInfoWithFilter1.SetFilterEnabled(true);
                        UpdateDetainButton();
                    }
                }
            }
        }

        private void llShowLicenseInfo_Click(object? sender, EventArgs e)
        {
            if (_selectedLicenseID <= 0) return;

            using var form = new fmShowLicenseInfo(_selectedLicenseID);
            form.ShowDialog(this);
        }

        private async void llShowLicenseHistory_Click(object? sender, EventArgs e)
        {
            if (_driverID <= 0) return;

            llShowLicenseHistory.Enabled = false;

            try
            {
                var driver = await _driverService.GetDriverByIDAsync(_driverID);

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
                    llShowLicenseHistory.Enabled = _driverID > 0;
            }
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(string.IsNullOrWhiteSpace(message) ? "Unable to complete the operation." : message,
                "Detain License", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btClose_Click(object? sender, EventArgs e)
        {
            if (_detainID > 0) DialogResult = DialogResult.OK;
            Close();
        }

        private void fmDetainLicenseApplication_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_isDetaining)
            {
                e.Cancel = true;
                return;
            }

            if (_detainID > 0) DialogResult = DialogResult.OK;
        }
    }
}
