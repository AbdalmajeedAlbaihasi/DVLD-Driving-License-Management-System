
using DVLD_Desktop_Net8.Test.Service;
using DVLD_Desktop_Net8.Test.Services;
using DVLDShared.DTOs.TestAppointment;

namespace DVLD_Desktop_Net8.Test
{
    public partial class fmListTestAppointments : Form
    {
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _TestType = 1;

        private readonly TestAppointmentService _testAppointmentService =
            new TestAppointmentService();

        private readonly TestService _testService =
            new TestService();

        private List<TestAppointmentListDTO>? _testAppointments;


        public fmListTestAppointments()
        {
            InitializeComponent();
        }

        public fmListTestAppointments(
            int localDrivingLicenseApplicationID) : this()
        {
            _LocalDrivingLicenseApplicationID =
                localDrivingLicenseApplicationID;
        }

        public fmListTestAppointments(
            int localDrivingLicenseApplicationID,
            int testType) : this()
        {
            _LocalDrivingLicenseApplicationID =
                localDrivingLicenseApplicationID;

            _TestType = testType;
        }


        private void _FillRecordsCount()
        {
            int count = _testAppointments?.Count ?? 0;

            labRecordsCount.Text = $"Total Records: {count}";
        }

        private void _LoadTestTypeImageAndTitle()
        {

            switch (_TestType)
            {
                case 1:
                    lblTitle.Text = "Vision Test Appointments";
                    pbTestTypeImage.Image = Properties.Resources.Vision_512;
                    break;

                case 2:
                    lblTitle.Text = "Written Test Appointments";
                    pbTestTypeImage.Image = Properties.Resources.Written_Test_512;
                    break;

                case 3:
                    lblTitle.Text = "Street Test Appointments";
                    pbTestTypeImage.Image = Properties.Resources.driving_test_512;
                    break;
            }

            Text = lblTitle.Text;

            pbTestTypeImage.Visible = true;
            pbTestTypeImage.SizeMode = PictureBoxSizeMode.Zoom;


            Text = lblTitle.Text;

            pbTestTypeImage.Visible = true;
            pbTestTypeImage.SizeMode = PictureBoxSizeMode.Zoom;
            pbTestTypeImage.BringToFront();
        }

        private async void fmListTestAppointments_Load(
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

            _LoadTestTypeImageAndTitle();

            dgvLicenseTestAppointments.ReadOnly = true;

            dgvLicenseTestAppointments.AllowUserToAddRows = false;

            dgvLicenseTestAppointments.AllowUserToDeleteRows = false;

            dgvLicenseTestAppointments.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLicenseTestAppointments.MultiSelect = false;

            dgvLicenseTestAppointments.AutoGenerateColumns = true;

            try
            {
                await ctrlDrivingLicenseApplicationInfo2
                    .LoadData(_LocalDrivingLicenseApplicationID);

                await LoadDataOfAppointments();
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

        private async Task<bool> LoadDataOfAppointments()
        {
            try
            {
                var appointments = await _testAppointmentService
                    .GetApplicationTestAppointmentsPerTestTypeAsync(
                        _LocalDrivingLicenseApplicationID,
                        _TestType);

                if (appointments == null)
                {
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(
                            _testAppointmentService.LastError)
                            ? "Failed to load test appointments."
                            : _testAppointmentService.LastError,
                        "Test Appointments Loading Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return false;
                }

                _testAppointments = appointments
                    .OrderByDescending(a => a.TestAppointmentID)
                    .ToList();

                dgvLicenseTestAppointments.DataSource = null;

                dgvLicenseTestAppointments.DataSource =
                    _testAppointments;

                if (dgvLicenseTestAppointments.Columns.Count >= 4)
                {
                    dgvLicenseTestAppointments.Columns[
                        nameof(TestAppointmentListDTO.TestAppointmentID)]
                        .HeaderText = "Appointment ID";

                    dgvLicenseTestAppointments.Columns[
                        nameof(TestAppointmentListDTO.AppointmentDate)]
                        .HeaderText = "Appointment Date";

                    dgvLicenseTestAppointments.Columns[
                        nameof(TestAppointmentListDTO.PaidFees)]
                        .HeaderText = "Paid Fees";

                    dgvLicenseTestAppointments.Columns[
                        nameof(TestAppointmentListDTO.IsLocked)]
                        .HeaderText = "Is Locked";

                    dgvLicenseTestAppointments.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                }

                _FillRecordsCount();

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

        private TestAppointmentListDTO? _GetSelectedAppointment()
        {
            if (dgvLicenseTestAppointments.CurrentRow == null ||
                dgvLicenseTestAppointments.SelectedRows.Count == 0)
                return null;

            return dgvLicenseTestAppointments.CurrentRow.DataBoundItem
                as TestAppointmentListDTO;
        }

        private void dgvLicenseTestAppointments_CellMouseDown(
            object? sender,
            DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right)
                return;

            dgvLicenseTestAppointments.ClearSelection();

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            dgvLicenseTestAppointments.CurrentCell =
                dgvLicenseTestAppointments.Rows[e.RowIndex]
                .Cells[e.ColumnIndex];

            dgvLicenseTestAppointments.Rows[e.RowIndex].Selected = true;
        }


        private void _AppointmentsMenu_Opening(
            object? sender,
            System.ComponentModel.CancelEventArgs e)
        {
            var appointment = _GetSelectedAppointment();

            if (appointment == null)
            {
                e.Cancel = true;
                return;
            }

            editToolStripMenuItem.Enabled =
                !appointment.IsLocked;

            takeTestToolStripMenuItem.Enabled = true;

            takeTestToolStripMenuItem.Text =
                appointment.IsLocked
                    ? "View Test / Edit Notes"
                    : "Take Test";
        }


        private async void btnAddNewAppointment_Click(
            object sender, EventArgs e)
        {
            btnAddNewAppointment.Enabled = false;

            try
            {
                bool loaded = await LoadDataOfAppointments();

                if (!loaded || _testAppointments == null)
                    return;

                bool hasActiveAppointment =
                    _testAppointments.Any(a => !a.IsLocked);

                if (hasActiveAppointment)
                {
                    MessageBox.Show(
                        "An active appointment already exists for this test.",
                        "Not Allowed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                var lastAppointment = _testAppointments
                    .OrderByDescending(a => a.TestAppointmentID)
                    .FirstOrDefault();

                if (lastAppointment != null)
                {
                    int? testID = await _testAppointmentService
                        .GetTestIDAsync(
                            lastAppointment.TestAppointmentID);

                    if (testID == null || testID <= 0)
                    {
                        MessageBox.Show(
                            "Previous test result was not found.",
                            "Previous Test Result Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    var lastTest = await _testService
                        .GetTestByIdAsync(testID.Value);

                    if (lastTest == null)
                    {
                        MessageBox.Show(
                            "Failed to load previous test result.",
                            "Previous Test Loading Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    if (lastTest.TestResult)
                    {
                        MessageBox.Show(
                            "Applicant has already passed this test.",
                            "Not Allowed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                using (fmScheduleTest frm = new fmScheduleTest(
                    _LocalDrivingLicenseApplicationID,
                    _TestType))
                {
                    frm.ShowDialog(this);
                }

                await LoadDataOfAppointments();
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
                btnAddNewAppointment.Enabled = true;
            }
        }

        private async void editToolStripMenuItem_Click(
            object? sender, EventArgs e)
        {
            var appointment = _GetSelectedAppointment();

            if (appointment == null)
                return;

            if (appointment.IsLocked)
            {
                MessageBox.Show(
                    "This appointment is locked and cannot be updated.",
                    "Not Allowed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (fmScheduleTest frm = new fmScheduleTest(
                    _LocalDrivingLicenseApplicationID,
                    _TestType,
                    appointment.TestAppointmentID))
                {
                    frm.ShowDialog(this);
                }

                await LoadDataOfAppointments();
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

        private async void takeTestToolStripMenuItem_Click(
            object? sender, EventArgs e)
        {
            var appointment = _GetSelectedAppointment();

            if (appointment == null)
                return;

            try
            {
                if (appointment.IsLocked)
                {
                    int? testID = await _testAppointmentService
                        .GetTestIDAsync(
                            appointment.TestAppointmentID);

                    if (testID == null || testID <= 0)
                    {
                        MessageBox.Show(
                            "Test result was not found.",
                            "Test Result Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }
                }

                using (fmTakeTest frm = new fmTakeTest(
                    appointment.TestAppointmentID,
                    _TestType))
                {
                    frm.ShowDialog(this);
                }

                await LoadDataOfAppointments();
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

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ctrlDrivingLicenseApplicationInfo2_Load(object sender, EventArgs e)
        {

        }

        private void dgvLicenseTestAppointments_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
