
using DVLD_Desktop_Net8.Application.Services;
using DVLD_Desktop_Net8.Applications.Services;
using DVLD_Desktop_Net8.License_Classes.Services;
using DVLD_Desktop_Net8.Local_Driving_License_Application.Services;
using DVLDShared.DTOs.LicenseClass;
using DVLDShared.DTOs.LocalDrivingLicenseApplications;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Local_Driving_License_Application
{
    public partial class fmAddLocalDrivingLicenseApplication : Form
    {
        private readonly LocalDrivingLicenseApplicationService _localService =
            new LocalDrivingLicenseApplicationService();

        private readonly ApplicationService _applicationService =
            new ApplicationService();

        private readonly ManageApplicationTypesService _applicationTypes =
            new ManageApplicationTypesService();

        private readonly LicenseClassesService _licenseClasses =
            new LicenseClassesService();

        private readonly int _localApplicationID;

        private decimal _applicationFees;
        private DateTime _applicationDate;
        private int _originalLicenseClassID;
        private bool _ready;

        public fmAddLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _localApplicationID = -1;
        }

        public fmAddLocalDrivingLicenseApplication(int localApplicationID)
            : this()
        {
            _localApplicationID = localApplicationID;
        }

        private async void fmNewLocalDrivingLicenseApplication_Load(
            object sender, EventArgs e)
        {
            btSave.Enabled = false;
            UseWaitCursor = true;

            try
            {
                bool classesLoaded = await LoadLicenseClassesAsync();

                if (!classesLoaded)
                    return;

                if (_localApplicationID <= 0)
                {
                    _ready = await LoadAddModeAsync();
                }
                else
                {
                    _ready = await LoadUpdateModeAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                {
                    UseWaitCursor = false;
                    btSave.Enabled = _ready;
                }
            }
        }

        private async Task<bool> LoadLicenseClassesAsync()
        {
            List<LicenseClassesNameDTO>? classes =
                await _licenseClasses.GetAllLicenseClassesNameAsync();

            if (classes == null || classes.Count == 0)
            {
                MessageBox.Show("Unable to load license classes.", "License Classes Loading Failed", MessageBoxButtons.OK, MessageBoxIcon.Error); return false;
            }

            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.DisplayMember = nameof(LicenseClassesNameDTO.ClassName);
            comboBox1.ValueMember = nameof(LicenseClassesNameDTO.LicenseClassId);
            comboBox1.DataSource = classes;

            return true;
        }

        private async Task<bool> LoadAddModeAsync()
        {
            lblTitle.Text = "New Local Driving License Application";

            _applicationDate = DateTime.Now;

            lbApplicationID.Text = "[???]";
            lbApplicationDate.Text =
                _applicationDate.ToString("dd/MM/yyyy");

            lbCreatedBy.Text =
                DVLD_Desktop_Net8.CurrentUser.UserName ?? "[???]";

            var feesResult =
                await _applicationTypes.GetApplicationTypeFeesById(1);

            if (feesResult == null || !feesResult.Success)
            {
                MessageBox.Show(
                        feesResult?.Message ?? "Unable to load application fees.",
                        "Application Fees Loading Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                return false;
            }

            _applicationFees = feesResult.Fees;
            lbApplicationFees.Text = _applicationFees.ToString("0.00");

            return true;
        }

        private async Task<bool> LoadUpdateModeAsync()
        {
            lblTitle.Text = "Update Local Driving License Application";

            var localInfo = await _localService
                .GetLocalDrivingLicenseApplicationInfoByIDAsync(
                    _localApplicationID);

            if (localInfo == null || localInfo.ApplicationID <= 0)
            {
                MessageBox.Show(
                    "Local driving license application was not found.",
                    "Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            var applicationInfo = await _applicationService
                .GetApplicationByLocalDrivingLicenseApplicationId(
                    localInfo.ApplicationID);

            if (applicationInfo == null)
            {
                MessageBox.Show(
                     "Unable to load application information.",
                     "Application Loading Failed",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Error);

                return false;
            }

            if (applicationInfo.ApplicationStatus != 1)
            {
                MessageBox.Show(
                    "Only new applications can be edited.",
                    "Not Allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            _originalLicenseClassID = localInfo.LicenseClassID;
            _applicationFees = applicationInfo.PaidFees;
            _applicationDate = applicationInfo.ApplicationDate;

            lbApplicationID.Text = _localApplicationID.ToString();
            lbApplicationDate.Text =
                _applicationDate.ToString("dd/MM/yyyy");

            lbApplicationFees.Text = _applicationFees.ToString("0.00");
            lbCreatedBy.Text = applicationInfo.CreatedByUser;

            ucPersonCardWithFilter1.SetPersonID(applicationInfo.PersonId);
            ucPersonCardWithFilter1.Enabled = false;

            comboBox1.SelectedValue = _originalLicenseClassID;

            if (comboBox1.SelectedValue is not int selectedClass ||
                selectedClass != _originalLicenseClassID)
            {
                MessageBox.Show(
                    "The original license class was not found.",
                    "License Class Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }

            tabControl1.SelectedTab = tabPage2;

            return true;
        }

        private async void btSave_Click(object sender, EventArgs e)
        {
            if (!_ready)
                return;

            if (comboBox1.SelectedValue is not int licenseClassID ||
                licenseClassID <= 0)
            {
                MessageBox.Show(
                    "Please select a valid license class.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            btSave.Enabled = false;

            try
            {
                if (_localApplicationID <= 0)
                    await AddApplicationAsync(licenseClassID);
                else
                    await UpdateApplicationAsync(licenseClassID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                            $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                            "Operation Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    btSave.Enabled = _ready;
            }
        }

        private async Task AddApplicationAsync(int licenseClassID)
        {
            int personID = ucPersonCardWithFilter1._personID;
            int createdByUserID =
                DVLD_Desktop_Net8.CurrentUser.UserId ?? 0;

            if (personID <= 0)
            {
                MessageBox.Show(
                    "Please select a person first.",
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (createdByUserID <= 0)
            {
                MessageBox.Show(
    "No active user session was found. Please log in again.",
    "Session Not Found",
    MessageBoxButtons.OK,
    MessageBoxIcon.Warning);

                return;
            }

            var dto = new AddNewLocalDrivingLicenseApplicationDTO(
                personID,
                _applicationDate,
                licenseClassID,
                _applicationFees,
                createdByUserID);

            var result = await _localService
                .AddNewLocalDrivingLicenseApplicationAsync(dto);

            if (result == null || !result.Success)
            {
                MessageBox.Show(
                 result?.Message ??
                 _localService.LastError ??
                 "Unable to add the application.",
                 "Application Creation Failed",
                 MessageBoxButtons.OK,
                 MessageBoxIcon.Error);

                return;
            }

            lbApplicationID.Text = result.ID.ToString();

            MessageBox.Show(
                result.Message,
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private async Task UpdateApplicationAsync(int licenseClassID)
        {
            if (licenseClassID == _originalLicenseClassID)
            {
                MessageBox.Show(
                    "No changes were made.",
                    "Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            var dto = new UpdateLocalDrivingLicenseApplicationDTO
            {
                LocalDrivingLicenseApplicationID = _localApplicationID,
                LicenseClassID = licenseClassID
            };

            var result = await _localService
                .UpdateLocalDrivingLicenseApplicationAsync(dto);

            if (result == null || !result.Success)
            {
                MessageBox.Show(
                    result?.Message ??
                    _localService.LastError ??
                    "Unable to update the application.",
                    "Application Update Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            _originalLicenseClassID = licenseClassID;

            MessageBox.Show(
                result.Message,
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPage2;
        }
    }
}
