
using DVLD_Desktop_Net8.Test.Controls;
using DVLD_Desktop_Net8.Test.Services;
using DVLDShared.DTOs.Tests;

namespace DVLD_Desktop_Net8.Test
{
    public partial class fmTakeTest : Form
    {
        private readonly TestService _testService =
            new TestService();

        private int _AppointmentID = -1;
        private int _TestType = 1;

        private TestDTO? _Test;

        public fmTakeTest()
        {
            InitializeComponent();
            _RegisterEvents();
        }

        public fmTakeTest(int appointmentID, int testType)
        {
            InitializeComponent();

            _AppointmentID = appointmentID;
            _TestType = testType;

            _RegisterEvents();
        }

        private void _RegisterEvents()
        {
            Load += fmTakeTest_Load;
            btSave.Click += btSave_Click;
            btClose.Click += btClose_Click;
        }

        private async void fmTakeTest_Load(
            object sender, EventArgs e)
        {
            btSave.Enabled = false;
            lblUserMessage.Visible = false;

            if (_AppointmentID <= 0 ||
                _TestType < 1 || _TestType > 3)
            {
                MessageBox.Show(
                    "Invalid test appointment information.",
                    "Invalid Test Appointment",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                Close();
                return;
            }

            ctrlSecheduledTest1.TestTypeID =
                (ctrlSecheduledTest.enTestType)_TestType;

            bool loaded = await ctrlSecheduledTest1.LoadInfo(
                _AppointmentID);

            if (!loaded)
                return;

            int testID = ctrlSecheduledTest1.TestID;

            if (testID > 0)
            {
                _Test = await _testService.GetTestByIdAsync(testID);

                if (_Test == null)
                {
                    MessageBox.Show(
                        "Failed to load test information.",
                        "Test Information Loading Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                rbPass.Checked = _Test.TestResult;
                rbFail.Checked = !_Test.TestResult;

                txtNotes.Text = _Test.Notes ?? "";

                rbPass.Enabled = false;
                rbFail.Enabled = false;

                lblUserMessage.Visible = true;

                btSave.Enabled = true;
            }
            else
            {
                if (ctrlSecheduledTest1.IsLocked)
                {
                    MessageBox.Show(
                        "This appointment is locked.",
                        "Appointment Locked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
                rbPass.Checked = false;
                rbFail.Checked = false;

                rbPass.Enabled = true;
                rbFail.Enabled = true;

                txtNotes.Clear();

                _Test = null;

                btSave.Enabled = true;
            }
        }

        private void ctrlSecheduledTest1_Load(
            object sender, EventArgs e)
        {
        }

        private void btClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void btSave_Click(object sender, EventArgs e)
        {
            if (_AppointmentID <= 0)
                return;

            if (_Test == null && !rbPass.Checked && !rbFail.Checked)
            {
                MessageBox.Show(
                    "Please select Pass or Fail.",
                    "Test Result Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string notes = txtNotes.Text.Trim();

            if (notes.Length > 500)
            {
                MessageBox.Show(
                    "Notes cannot exceed 500 characters.",
                    "Invalid Notes Length",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (_Test == null)
            {
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to save? You cannot change the Pass/Fail result after saving.",
                    "Confirm Test Result",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirm == DialogResult.No)
                    return;
            }

            btSave.Enabled = false;

            try
            {
                if (_Test == null)
                {
                    int userID =
                        DVLD_Desktop_Net8.CurrentUser.UserId ?? 0;

                    if (userID <= 0)
                    {
                        MessageBox.Show(
                            "No active user session was found.",
                            "User Not Found",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    var dto = new AddNewTestDTO(
                        _AppointmentID,
                        rbPass.Checked,
                        notes,
                        userID);

                    var result = await _testService.AddNewTest(dto);

                    if (result == null || !result.Success)
                    {
                        MessageBox.Show(
                            result?.Message ??
                            _testService.LastError ??
                            "Failed to save test.",
                            "Test Saving Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    _Test = new TestDTO(
                        result.ID,
                        _AppointmentID,
                        rbPass.Checked,
                        notes,
                        userID);

                    rbPass.Enabled = false;
                    rbFail.Enabled = false;

                    lblUserMessage.Visible = true;

                    MessageBox.Show(
                        "Test result saved successfully.",
                        "Test Result Saved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    var dto = new UpdateTestDTO(
                        _Test.TestId,
                        _Test.TestAppointmentId,
                        _Test.TestResult,
                        notes,
                        _Test.CreatedByUserId);

                    var result = await _testService.UpdateTestAsync(dto);

                    if (result == null || !result.Success)
                    {
                        MessageBox.Show(
                            result?.Message ??
                            _testService.LastError ??
                            "Failed to update test.",
                            "Test Update Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    _Test.Notes = notes;

                    MessageBox.Show(
                        "Test notes updated successfully.",
                        "Test Notes Updated",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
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
                    btSave.Enabled = true;
            }
        }

        private void fmTakeTest_Load_1(object sender, EventArgs e)
        {

        }
    }
}
