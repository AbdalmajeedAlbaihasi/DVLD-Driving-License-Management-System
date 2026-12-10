
using DVLD_Desktop_Net8.Test.Controls;

namespace DVLD_Desktop_Net8.Test
{
    public partial class fmScheduleTest : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _TestType = 1;
        private int _AppointmentID = -1;

        public fmScheduleTest()
        {
            InitializeComponent();

            btClose.Click += btnClose_Click;
        }

        public fmScheduleTest(
            int localDrivingLicenseApplicationID,
            int testType,
            int appointmentID = -1)
        {
            InitializeComponent();

            _LocalDrivingLicenseApplicationID =
                localDrivingLicenseApplicationID;

            _TestType = testType;
            _AppointmentID = appointmentID;

            btClose.Click += btnClose_Click;
        }

        private async void fmScheduleTest_Load(
            object sender, EventArgs e)
        {
            if (_LocalDrivingLicenseApplicationID <= 0 ||
                _TestType < 1 || _TestType > 3)
            {
                MessageBox.Show(
                    "Invalid application ID or test type.",
                    "Invalid Test Appointment Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            try
            {
                crlScheduleTest1.TestTypeID =
                    (crlScheduleTest.enTestType)_TestType;

                await crlScheduleTest1.LoadInfo(
                    _LocalDrivingLicenseApplicationID,
                    _AppointmentID);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void crlScheduleTest1_Load(
            object sender, EventArgs e)
        {
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btClose_Click(object sender, EventArgs e)
        {

        }
    }
}
