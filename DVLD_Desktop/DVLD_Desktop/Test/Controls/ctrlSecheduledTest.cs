
using DVLD_Desktop_Net8.Applications.Services;
using DVLD_Desktop_Net8.Local_Driving_License_Application.Services;
using DVLD_Desktop_Net8.Test.Service;
using DVLDShared.DTOs.TestAppointment;

namespace DVLD_Desktop_Net8.Test.Controls
{
    public partial class ctrlSecheduledTest : UserControl
    {
        private readonly TestAppointmentService _testAppointmentService =
            new TestAppointmentService();

        private readonly LocalDrivingLicenseApplicationService
            _localDrivingLicenseApplicationService =
            new LocalDrivingLicenseApplicationService();

        private readonly ApplicationService _applicationService =
            new ApplicationService();

        public enum enTestType
        {
            VisionTest = 1,
            WrittenTest = 2,
            StreetTest = 3
        }

        private enTestType _TestTypeID = enTestType.VisionTest;

        private int _TestAppointmentID = -1;
        private int _TestID = -1;

        public int TestAppointmentID => _TestAppointmentID;

        public int TestID => _TestID;

        public bool IsLocked { get; private set; }

        public DateTime AppointmentDate { get; private set; }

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
                        groupBox1.Text = "Vision Test";
                        break;

                    case enTestType.WrittenTest:
                        groupBox1.Text = "Written Test";
                        break;

                    case enTestType.StreetTest:
                        groupBox1.Text = "Street Test";
                        break;
                }
            }
        }

        public ctrlSecheduledTest()
        {
            InitializeComponent();

            dtpTestDate.Enabled = false;
            dtpTestDate.MinDate = DateTime.Today;
            dtpTestDate.Value = DateTime.Today;
        }

        public async Task<bool> LoadInfo(int testAppointmentID)
        {
            _TestAppointmentID = -1;
            _TestID = -1;
            IsLocked = false;

            if (testAppointmentID <= 0)
                return false;

            try
            {
                TestAppointmentDTO? appointment =
                    await _testAppointmentService
                        .GetTestAppointmentInfoByIDAsync(
                            testAppointmentID);

                if (appointment == null)
                {
                    MessageBox.Show(
                        "Test appointment was not found.",
                        "Appointment Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                if (appointment.TestTypeId != (int)_TestTypeID)
                {
                    MessageBox.Show(
                        "Invalid test type.",
                        "Invalid Test Type",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                var localApplication =
                    await _localDrivingLicenseApplicationService
                        .GetOneLocalDrivingLicenseApplicationsAsync(
                            appointment.LocalDrivingLicenseApplicationId);

                if (localApplication == null)
                {
                    MessageBox.Show(
                        "Local driving license application was not found.",
                        "Application Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }


                var localInfo = await _localDrivingLicenseApplicationService
                    .GetLocalDrivingLicenseApplicationInfoByIDAsync(appointment.LocalDrivingLicenseApplicationId);

                if (localInfo == null || localInfo.ApplicationID <= 0)
                {
                    MessageBox.Show("Unable to find the base Application ID.", "Application ID Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var application = await _applicationService
                    .GetApplicationByLocalDrivingLicenseApplicationId(localInfo.ApplicationID);


                if (application == null)
                {
                    MessageBox.Show(
                        "Application information was not found.",
                        "Application Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                var appointments =
                    await _testAppointmentService
                        .GetApplicationTestAppointmentsPerTestTypeAsync(
                            appointment.LocalDrivingLicenseApplicationId,
                            appointment.TestTypeId);

                if (appointments == null)
                {
                    MessageBox.Show(
                        "Failed to load test appointments.",
                        "Test Appointments Loading Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return false;
                }

                var orderedAppointments = appointments
                    .OrderBy(a => a.TestAppointmentID)
                    .ToList();

                int trial = orderedAppointments.FindIndex(
                    a => a.TestAppointmentID == testAppointmentID) + 1;

                if (trial <= 0)
                {
                    MessageBox.Show(
                        "Appointment was not found in the application.",
                        "Appointment Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return false;
                }

                lblLocalDrivingLicenseAppID.Text =
                    appointment.LocalDrivingLicenseApplicationId.ToString();

                lblDrivingClass.Text =
                    localApplication.DrivingClass;

                lblFullName.Text =
                    application.Applicant;

                lblTrial.Text = trial.ToString();

                dtpTestDate.Value = appointment.AppointmentDate;

                lblFees.Text = appointment.PaidFees.ToString("0.##");

                int? testID = await _testAppointmentService
                    .GetTestIDAsync(testAppointmentID);

                _TestID = testID.HasValue && testID.Value > 0
                    ? testID.Value
                    : -1;

                lblTestID.Text = _TestID > 0
                    ? _TestID.ToString()
                    : "Not Taken Yet";

                _TestAppointmentID = appointment.TestAppointmentId;
                AppointmentDate = appointment.AppointmentDate;
                IsLocked = appointment.IsLocked;

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }

        private void dtpTestDate_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
