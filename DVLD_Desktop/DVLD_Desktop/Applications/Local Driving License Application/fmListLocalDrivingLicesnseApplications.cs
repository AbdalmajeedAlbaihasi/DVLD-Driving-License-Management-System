
using DVLD_Desktop_Net8.Applications.Services;
using DVLD_Desktop_Net8.License;
using DVLD_Desktop_Net8.License.Local_Licenses;
using DVLD_Desktop_Net8.License.Services;
using DVLD_Desktop_Net8.Local_Driving_License_Application.Services;
using DVLD_Desktop_Net8.Test;
using DVLDShared.DTOs.LocalDrivingLicenseApplications;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Local_Driving_License_Application
{
    public partial class fmListLocalDrivingLicesnseApplications : Form
    {
        private readonly LocalDrivingLicenseApplicationService _localService = new LocalDrivingLicenseApplicationService();
        private readonly ApplicationService _applicationService = new ApplicationService();
        private readonly LicenseService _licenseService = new LicenseService();
        private List<LocalDrivingLicenseApplicationListDTO> _applications = new();

        public enum enMode { AddNew = 0, Update = 1 }

        public fmListLocalDrivingLicesnseApplications()
        {
            InitializeComponent();

            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            editApplicationToolStripMenuItem.Click += editApplicationToolStripMenuItem_Click;
            deleteApplicationToolStripMenuItem.Click += deleteApplicationToolStripMenuItem_Click;
            issueDrivingLicenseToolStripMenuItem.Click += issueDrivingLicenseToolStripMenuItem_Click;
            showLicenseToolStripMenuItem.Click += showLicenseToolStripMenuItem_Click;
            showPersonLicenseHistoryToolStripMenuItem.Click += showPersonLicenseHistoryToolStripMenuItem_Click;
        }

        private async void fmLocalDrivingLicenseApplicationList_Load(object sender, EventArgs e)
        {
            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.SelectedIndex = 0;

            dgvLocalDrivingLicenseApplicationList.ReadOnly = true;
            dgvLocalDrivingLicenseApplicationList.AllowUserToAddRows = false;
            dgvLocalDrivingLicenseApplicationList.AllowUserToDeleteRows = false;
            dgvLocalDrivingLicenseApplicationList.MultiSelect = false;
            dgvLocalDrivingLicenseApplicationList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvLocalDrivingLicenseApplicationList.AutoGenerateColumns = true;

            await LoadDataOfLocalDriving();
        }

        private async Task LoadDataOfLocalDriving()
        {
            try
            {
                var result = await _localService.GetAllLocalDrivingLicenseApplication();

                if (result == null)
                {
                    MessageBox.Show("Unable to load applications.", "Application Loading Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _applications = result;
                ApplyFilter();

                SetColumnWidth("DrivingClass", 240);
                SetColumnWidth("FullName", 240);
                SetColumnWidth("NationalNo", 130);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetColumnWidth(string columnName, int width)
        {
            if (dgvLocalDrivingLicenseApplicationList.Columns.Contains(columnName))
                dgvLocalDrivingLicenseApplicationList.Columns[columnName]!.Width = width;
        }

        private void ApplyFilter()
        {
            string filter = cbFilterBy.Text;
            string value = txtFilterValue.Text.Trim();
            IEnumerable<LocalDrivingLicenseApplicationListDTO> query = _applications;

            if (!string.IsNullOrWhiteSpace(value))
            {
                query = filter switch
                {
                    "L.D.L.App ID" => query.Where(x => x.LDLAppID.ToString().StartsWith(value)),
                    "Driving Class" => query.Where(x => (x.DrivingClass ?? "").Contains(value, StringComparison.OrdinalIgnoreCase)),
                    "National No" => query.Where(x => (x.NationalNo ?? "").Contains(value, StringComparison.OrdinalIgnoreCase)),
                    "Full Name" => query.Where(x => (x.FullName ?? "").Contains(value, StringComparison.OrdinalIgnoreCase)),
                    "Application Date" => query.Where(x => x.ApplicationDate.ToString("yyyy-MM-dd").Contains(value) || x.ApplicationDate.ToShortDateString().Contains(value)),
                    "Passed Tests" => query.Where(x => x.PassedTests.ToString() == value),
                    "Status" => query.Where(x => (x.Status ?? "").Contains(value, StringComparison.OrdinalIgnoreCase)),
                    _ => query
                };
            }

            dgvLocalDrivingLicenseApplicationList.DataSource = null;
            dgvLocalDrivingLicenseApplicationList.DataSource = query.ToList();
            labRecordsCount.Text = $"Total Records: {dgvLocalDrivingLicenseApplicationList.Rows.Count}";
        }

        private LocalDrivingLicenseApplicationListDTO? GetSelectedApplication()
        {
            return dgvLocalDrivingLicenseApplicationList.CurrentRow?.DataBoundItem as LocalDrivingLicenseApplicationListDTO;
        }

        private int? GetSelectedApplicationID()
        {
            var application = GetSelectedApplication();

            if (application != null) return application.LDLAppID;

            MessageBox.Show("Please select an application first.", "No Application Selected",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);

            return null;
        }

        private void cmsLocalDrivingLicenseApplications_Opening(object sender, CancelEventArgs e)
        {
            var application = GetSelectedApplication();

            if (application == null)
            {
                e.Cancel = true;
                return;
            }

            bool isNew = string.Equals(application.Status, "New", StringComparison.OrdinalIgnoreCase);
            bool isCompleted = string.Equals(application.Status, "Completed", StringComparison.OrdinalIgnoreCase);
            int passedTests = application.PassedTests;

            showApplicationDetailsToolStripMenuItem.Enabled = true;
            editApplicationToolStripMenuItem.Enabled = isNew;
            deleteApplicationToolStripMenuItem.Enabled = isNew;
            cancelApplicationToolStripMenuItem.Enabled = isNew;

            scheduleTestsToolStripMenuItem.Enabled = isNew && passedTests < 3;
            scheduleVisionTestToolStripMenuItem.Enabled = isNew && passedTests == 0;
            scheduleWrittenTestToolStripMenuItem.Enabled = isNew && passedTests == 1;
            scheduleStreetTestToolStripMenuItem.Enabled = isNew && passedTests == 2;

            issueDrivingLicenseToolStripMenuItem.Enabled = isNew && passedTests >= 3;
            showLicenseToolStripMenuItem.Enabled = isCompleted;
            showPersonLicenseHistoryToolStripMenuItem.Enabled = true;
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int? id = GetSelectedApplicationID();
            if (id == null) return;

            using var form = new fmLocalDrivingLicenseApplicationInfo(id.Value);
            form.ShowDialog(this);
        }

        private async void editApplicationToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var application = GetSelectedApplication();
            if (application == null) return;

            if (!string.Equals(application.Status, "New", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Only new applications can be edited.", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new fmAddLocalDrivingLicenseApplication(application.LDLAppID);

            if (form.ShowDialog(this) == DialogResult.OK)
                await LoadDataOfLocalDriving();
        }

        private async void deleteApplicationToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var application = GetSelectedApplication();
            if (application == null) return;

            if (!string.Equals(application.Status, "New", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Only new applications can be deleted.", "Not Allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int id = application.LDLAppID;

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to permanently delete application [{id}]?",
                "Confirm Application Deletion", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes) return;

            deleteApplicationToolStripMenuItem.Enabled = false;

            try
            {
                bool deleted = await _localService.DeleteLocalDrivingLicenseApplicationAsync(id);

                if (!deleted)
                {
                    string error = string.IsNullOrWhiteSpace(_localService.LastError)
                        ? "Unable to delete the application." : _localService.LastError;

                    MessageBox.Show(error, "Application Deletion Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Application deleted successfully.", "Application Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadDataOfLocalDriving();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                deleteApplicationToolStripMenuItem.Enabled = true;
            }
        }

        private async void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var application = GetSelectedApplication();
            if (application == null) return;

            if (!string.Equals(application.Status, "New", StringComparison.OrdinalIgnoreCase)) return;

            int id = application.LDLAppID;

            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to cancel application [{id}]?",
                "Confirm Application Cancellation", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);

            if (confirmation != DialogResult.Yes) return;

            cancelApplicationToolStripMenuItem.Enabled = false;

            try
            {
                var dto = new UpdateStatusDTO(id, 2);
                var result = await _localService.UpdateLocalDrivingLicenseApplicationStatus(id, dto);

                if (result == null || !result.Success)
                {
                    MessageBox.Show(result?.Message ?? _localService.LastError ?? "Unable to cancel the application.",
                        "Application Cancellation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show("Application cancelled successfully.", "Application Cancelled",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                await LoadDataOfLocalDriving();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cancelApplicationToolStripMenuItem.Enabled = true;
            }
        }

        private async void issueDrivingLicenseToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var application = GetSelectedApplication();
            if (application == null) return;

            bool isNew = string.Equals(application.Status, "New", StringComparison.OrdinalIgnoreCase);

            if (!isNew || application.PassedTests < 3)
            {
                MessageBox.Show("The application must be active and all three tests must be passed.",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = new fmIssueDriverLicenseFirstTime(application.LDLAppID);

            if (form.ShowDialog(this) == DialogResult.OK)
                await LoadDataOfLocalDriving();
        }

        private async void showLicenseToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var application = GetSelectedApplication();
            if (application == null) return;

            showLicenseToolStripMenuItem.Enabled = false;

            try
            {
                var localInfo = await _localService.GetLocalDrivingLicenseApplicationInfoByIDAsync(application.LDLAppID);

                if (localInfo == null || localInfo.ApplicationID <= 0)
                {
                    MessageBox.Show("Unable to load application information.", "Application Loading Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var license = await _licenseService.GetLicenseInfoByApplicationIDAsync(localInfo.ApplicationID);

                if (license == null)
                {
                    MessageBox.Show("No issued license was found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var form = new fmShowLicenseInfo(license.LicenseId);
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                showLicenseToolStripMenuItem.Enabled = true;
            }
        }

        private async void showPersonLicenseHistoryToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var application = GetSelectedApplication();
            if (application == null) return;

            showPersonLicenseHistoryToolStripMenuItem.Enabled = false;

            try
            {
                var localInfo = await _localService.GetLocalDrivingLicenseApplicationInfoByIDAsync(application.LDLAppID);

                if (localInfo == null || localInfo.ApplicationID <= 0)
                {
                    MessageBox.Show("Unable to load application information.", "Application Loading Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var applicationInfo = await _applicationService.GetApplicationByLocalDrivingLicenseApplicationId(localInfo.ApplicationID);

                if (applicationInfo == null || applicationInfo.PersonId <= 0)
                {
                    MessageBox.Show("Unable to find the applicant.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var form = new fmShowPersonLicenseHistory(applicationInfo.PersonId);
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                showPersonLicenseHistoryToolStripMenuItem.Enabled = true;
            }
        }

        private async Task ScheduleTest(int testType)
        {
            var application = GetSelectedApplication();
            if (application == null) return;

            if (!string.Equals(application.Status, "New", StringComparison.OrdinalIgnoreCase)) return;
            if (application.PassedTests != testType - 1) return;

            using (var form = new fmListTestAppointments(application.LDLAppID, testType))
            {
                form.ShowDialog(this);
            }

            await LoadDataOfLocalDriving();
        }

        private async void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await ScheduleTest(1);
        }

        private async void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await ScheduleTest(2);
        }

        private async void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            await ScheduleTest(3);
        }

        private async void btAddNew_Click(object sender, EventArgs e)
        {
            using var form = new fmAddLocalDrivingLicenseApplication();

            if (form.ShowDialog(this) == DialogResult.OK)
                await LoadDataOfLocalDriving();
        }

        private void dataGridView1_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            dgvLocalDrivingLicenseApplicationList.ClearSelection();
            dgvLocalDrivingLicenseApplicationList.CurrentCell = dgvLocalDrivingLicenseApplicationList.Rows[e.RowIndex].Cells[e.ColumnIndex];
            dgvLocalDrivingLicenseApplicationList.Rows[e.RowIndex].Selected = true;
        }

        private void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtFilterValue.Visible = cbFilterBy.Text != "None";

            if (!txtFilterValue.Visible) txtFilterValue.Clear();

            ApplyFilter();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "L.D.L.App ID" || cbFilterBy.Text == "Passed Tests")
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void dgvLocalDrivingLicenseApplicationList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvLocalDrivingLicenseApplicationList_MouseDown(object sender, MouseEventArgs e)
        {
        }

        private void btClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
