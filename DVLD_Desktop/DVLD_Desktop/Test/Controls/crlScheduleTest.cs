
using DVLD_Desktop_Net8.Application.Services;
using DVLD_Desktop_Net8.Applications.Services;
using DVLD_Desktop_Net8.Local_Driving_License_Application.Services;
using DVLD_Desktop_Net8.Test.Service;
using DVLD_Desktop_Net8.Test.Services;
using DVLD_Desktop_Net8.Test_Type.Services;
using DVLDShared.DTOs.TestAppointment;
using System.Globalization;

namespace DVLD_Desktop_Net8.Test.Controls
{
    public partial class crlScheduleTest : UserControl
    {
        private readonly TestAppointmentService _testAppointmentService =
            new TestAppointmentService();

        private readonly RetakeTestService _retakeTestService =
            new RetakeTestService();

        private readonly TestService _testService =
            new TestService();

        private readonly TestTypeService _testTypeService =
            new TestTypeService();

        private readonly LocalDrivingLicenseApplicationService
            _localDrivingLicenseApplicationService =
            new LocalDrivingLicenseApplicationService();

        private readonly ApplicationService _applicationService =
            new ApplicationService();

        private readonly ManageApplicationTypesService
            _applicationTypesService =
            new ManageApplicationTypesService();

        public enum enMode
        {
            AddNew = 0,
            Update = 1
        }

        public enum enTestType
        {
            VisionTest = 1,
            WrittenTest = 2,
            StreetTest = 3
        }

        private enMode _Mode = enMode.AddNew;
        private enTestType _TestTypeID = enTestType.VisionTest;

        private int _LocalDrivingLicenseApplicationID = -1;
        private int _TestAppointmentID = -1;

        private decimal _testFees = 0;
        private decimal _retakeFees = 0;

        private bool _isRetake = false;

        private TestAppointmentDTO? _testAppointment;

        private List<TestAppointmentListDTO> _appointments =
            new List<TestAppointmentListDTO>();

        public crlScheduleTest()
        {
            InitializeComponent();

            lblUserMessage.Visible = false;
            btnSave.Enabled = false;
        }

        public enTestType TestTypeID
        {
            get
            {
                return _TestTypeID;
            }
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case enTestType.VisionTest:
                        gbTestType.Text = "Vision Test";
                        break;

                    case enTestType.WrittenTest:
                        gbTestType.Text = "Written Test";
                        break;

                    case enTestType.StreetTest:
                        gbTestType.Text = "Street Test";
                        break;
                }
            }
        }

        private void ShowMessage(string message)
        {
            lblUserMessage.Text = message;
            lblUserMessage.Visible = true;

            btnSave.Enabled = false;
            dtpTestDate.Enabled = false;
        }

        private void UpdateFees()
        {
            lblFees.Text = _testFees.ToString(
                "0.##", CultureInfo.CurrentCulture);

            lblRetakeAppFees.Text = _retakeFees.ToString(
                "0.##", CultureInfo.CurrentCulture);

            lblTotalFees.Text =
                (_testFees + _retakeFees).ToString(
                    "0.##", CultureInfo.CurrentCulture);
        }

        private async Task<bool> HasPassedTestTypeAsync(int testTypeID)
        {
            var appointments = await _testAppointmentService
                .GetApplicationTestAppointmentsPerTestTypeAsync(
                    _LocalDrivingLicenseApplicationID,
                    testTypeID);

            if (appointments == null)
                return false;

            foreach (var appointment in appointments)
            {
                if (!appointment.IsLocked)
                    continue;

                int? testID = await _testAppointmentService
                    .GetTestIDAsync(appointment.TestAppointmentID);

                if (testID == null || testID <= 0)
                    continue;

                var test = await _testService.GetTestByIdAsync(
                    testID.Value);

                if (test != null && test.TestResult)
                    return true;
            }

            return false;
        }

        private async Task<bool> HandlePreviousTestConstraintAsync()
        {
            if (_TestTypeID == enTestType.VisionTest)
                return true;

            int requiredTestTypeID = (int)_TestTypeID - 1;

            bool hasPassed = await HasPassedTestTypeAsync(
                requiredTestTypeID);

            if (hasPassed)
                return true;

            if (_TestTypeID == enTestType.WrittenTest)
            {
                ShowMessage("Vision test must be passed first.");
            }
            else
            {
                ShowMessage("Written test must be passed first.");
            }

            return false;
        }

        private async Task<bool> LoadNewAppointmentAsync()
        {
            bool hasActiveAppointment = _appointments
                .Any(a => !a.IsLocked);

            if (hasActiveAppointment)
            {
                ShowMessage(
                    "An active appointment already exists.");

                return false;
            }

            var lastAppointment = _appointments
                .OrderByDescending(a => a.TestAppointmentID)
                .FirstOrDefault();

            if (lastAppointment != null)
            {
                int? testID = await _testAppointmentService
                    .GetTestIDAsync(lastAppointment.TestAppointmentID);

                if (testID == null || testID <= 0)
                {
                    ShowMessage(
                        "Previous test result was not found.");

                    return false;
                }

                var lastTest = await _testService
                    .GetTestByIdAsync(testID.Value);

                if (lastTest == null)
                {
                    ShowMessage("Failed to load previous test.");

                    return false;
                }

                if (lastTest.TestResult)
                {
                    ShowMessage(
                        "Applicant has already passed this test.");

                    return false;
                }

                _isRetake = true;

                var retakeFees = await _applicationTypesService
                    .GetApplicationTypeFeesById(7);

                if (retakeFees == null || !retakeFees.Success)
                {
                    ShowMessage(
                        "Failed to load retake test fees.");

                    return false;
                }

                _retakeFees = retakeFees.Fees;
            }

            var testType = await _testTypeService
                .GetOneTestType((int)_TestTypeID);

            if (testType == null)
            {
                ShowMessage("Failed to load test fees.");
                return false;
            }

            _testFees = testType.TestFees;

            lblRetakeTestAppID.Text =
                _isRetake ? "Pending" : "N/A";

            groupBox2.Enabled = _isRetake;

            lblTitle.Text = _isRetake
                ? "Schedule Retake Test"
                : "Schedule Test";

            dtpTestDate.MinDate = DateTime.Now;
            dtpTestDate.Value = DateTime.Now.AddDays(1);

            UpdateFees();

            return await HandlePreviousTestConstraintAsync();
        }

        private async Task<bool> LoadExistingAppointmentAsync()
        {
            _testAppointment = await _testAppointmentService
                .GetTestAppointmentInfoByIDAsync(_TestAppointmentID);

            if (_testAppointment == null)
            {
                ShowMessage("Test appointment was not found.");
                return false;
            }

            if (_testAppointment.LocalDrivingLicenseApplicationId !=
                _LocalDrivingLicenseApplicationID ||
                _testAppointment.TestTypeId != (int)_TestTypeID)
            {
                ShowMessage("Invalid appointment information.");
                return false;
            }

            _testFees = _testAppointment.PaidFees;

            var retakeAppointment = await _retakeTestService
                .GetRetakeTestAppointmentByIDAsync(_TestAppointmentID);

            if (retakeAppointment != null &&
                retakeAppointment.Success)
            {
                _isRetake = true;

                _retakeFees = retakeAppointment.RetakeFees;

                lblRetakeTestAppID.Text =
                    retakeAppointment.RetakeTestApplicationId.ToString();
            }
            else
            {
                _isRetake = false;
                _retakeFees = 0;

                lblRetakeTestAppID.Text = "N/A";
            }

            groupBox2.Enabled = _isRetake;

            lblTitle.Text = _isRetake
                ? "Update Retake Test"
                : "Update Test";

            dtpTestDate.MinDate = DateTime.Now;

            dtpTestDate.Value =
                _testAppointment.AppointmentDate >= dtpTestDate.MinDate
                    ? _testAppointment.AppointmentDate
                    : DateTime.Now.AddDays(1);

            UpdateFees();

            if (_testAppointment.IsLocked)
            {
                ShowMessage(
                    "This appointment is locked and cannot be updated.");

                return false;
            }

            return true;
        }

        public async Task LoadInfo(
            int localDrivingLicenseApplicationID,
            int appointmentID = -1)
        {
            btnSave.Enabled = false;
            lblUserMessage.Visible = false;

            _LocalDrivingLicenseApplicationID =
                localDrivingLicenseApplicationID;

            _TestAppointmentID = appointmentID;

            _Mode = appointmentID == -1
                ? enMode.AddNew
                : enMode.Update;

            _isRetake = false;
            _testFees = 0;
            _retakeFees = 0;

            if (_LocalDrivingLicenseApplicationID <= 0)
            {
                ShowMessage("Invalid application ID.");
                return;
            }

            var localApplication =
                await _localDrivingLicenseApplicationService
                    .GetOneLocalDrivingLicenseApplicationsAsync(
                        _LocalDrivingLicenseApplicationID);

            if (localApplication == null)
            {
                ShowMessage(
                    "Local driving license application was not found.");

                return;
            }


            var localInfo = await _localDrivingLicenseApplicationService
                .GetLocalDrivingLicenseApplicationInfoByIDAsync(_LocalDrivingLicenseApplicationID);

            if (localInfo == null || localInfo.ApplicationID <= 0)
            {
                ShowMessage("Unable to find the base Application ID.");
                return;
            }

            var application = await _applicationService
                .GetApplicationByLocalDrivingLicenseApplicationId(localInfo.ApplicationID);


            if (application == null)
            {
                ShowMessage("Application information was not found.");
                return;
            }

            if (application.ApplicationStatus != 1)
            {
                ShowMessage("Application is not active.");
                return;
            }

            lblLocalDrivingLicenseAppID.Text =
                _LocalDrivingLicenseApplicationID.ToString();

            lblDrivingClass.Text = localApplication.DrivingClass;
            lblFullName.Text = application.Applicant;

            _appointments = await _testAppointmentService
                .GetApplicationTestAppointmentsPerTestTypeAsync(
                    _LocalDrivingLicenseApplicationID,
                    (int)_TestTypeID)
                ?? new List<TestAppointmentListDTO>();

            lblTrial.Text = (_Mode == enMode.AddNew
                ? _appointments.Count + 1
                : _appointments.Count).ToString();

            dtpTestDate.Format = DateTimePickerFormat.Custom;
            dtpTestDate.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpTestDate.ShowUpDown = true;

            bool canSave;

            if (_Mode == enMode.AddNew)
                canSave = await LoadNewAppointmentAsync();
            else
                canSave = await LoadExistingAppointmentAsync();

            if (canSave)
            {
                btnSave.Enabled = true;
                dtpTestDate.Enabled = true;
                lblUserMessage.Visible = false;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_LocalDrivingLicenseApplicationID <= 0)
                return;

            if (dtpTestDate.Value <= DateTime.Now)
            {
                MessageBox.Show(
                    "Please select a future date and time for the test appointment.",
                    "Invalid Appointment Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int userID = DVLD_Desktop_Net8.CurrentUser.UserId ?? 0;

            if (userID <= 0)
            {
                MessageBox.Show(
                    "No active user session was found.",
                    "User Not Found",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            btnSave.Enabled = false;

            try
            {
                bool success = false;
                string message = "";

                if (_Mode == enMode.Update)
                {
                    if (_testAppointment == null)
                        return;

                    var dto = new UpdateTestAppointmentDTO(
                        _TestAppointmentID,
                        dtpTestDate.Value,
                        _testFees,
                        (int)_TestTypeID,
                        _LocalDrivingLicenseApplicationID,
                        _testAppointment.CreatedByUserId,
                        _testAppointment.IsLocked);

                    var result = await _testAppointmentService
                        .UpdateTestAppointmentAsync(dto);

                    success = result?.Success == true;

                    message = result?.Message ??
                        _testAppointmentService.LastError;
                }
                else if (_isRetake)
                {
                    var dto = new AddRetakeTestAppointmentDTO(
                        (int)_TestTypeID,
                        _LocalDrivingLicenseApplicationID,
                        dtpTestDate.Value,
                        userID);

                    var result = await _retakeTestService
                        .AddNewRetakeTestAppointmentAsync(dto);

                    success = result?.Success == true;

                    message = result?.Message ??
                        _retakeTestService.LastError;

                    if (success && result != null)
                    {
                        _TestAppointmentID = result.TestAppointmentId;

                        lblRetakeTestAppID.Text =
                            result.RetakeTestApplicationId.ToString();
                    }
                }
                else
                {
                    var dto = new AddNewTestAppointmentDTO(
                        (int)_TestTypeID,
                        _LocalDrivingLicenseApplicationID,
                        dtpTestDate.Value,
                        _testFees,
                        userID);

                    var result = await _testAppointmentService
                        .AddNewTestAppointmentAsync(dto);

                    success = result?.Success == true;

                    message = result?.Message ??
                        _testAppointmentService.LastError;

                    if (success && result != null)
                        _TestAppointmentID = result.ID;
                }

                if (success)
                {
                    MessageBox.Show(
                        "Test appointment saved successfully.",
                        "Appointment Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    FindForm()?.Close();
                }
                else
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(message)
                            ? "Failed to save appointment."
                            : message,
                        "Appointment Saving Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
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
                    btnSave.Enabled = true;
            }
        }
    }
}
