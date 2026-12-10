
using DVLD_Desktop_Net8.Applications.International_License.Services;
using DVLD_Desktop_Net8.Drivers.Services;
using DVLD_Desktop_Net8.License;
using DVLD_Desktop_Net8.License.International_Licenses;
using DVLDShared.DTOs.InternationalLicenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Applications.International_License
{
    public partial class fmListInternationalLicesnseApplications : Form
    {
        private readonly InternationalLicenseService _licenseService = new InternationalLicenseService();
        private readonly DriverService _driverService = new DriverService();
        private List<InternationalLicenseDTO> _licenses = new();

        public fmListInternationalLicesnseApplications()
        {
            InitializeComponent();

            Load += fmListInternationalLicesnseApplications_Load;
            btnClose.Click += btnClose_Click;
            btnNewApplication.Click += btnNewApplication_Click;

            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            cbIsReleased.SelectedIndexChanged += cbIsReleased_SelectedIndexChanged;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;

            dgvInternationalLicenses.CellMouseDown += dgvInternationalLicenses_CellMouseDown;
            cmsApplications.Opening += cmsApplications_Opening;

            showPersonDetailsToolStripMenuItem.Click += showPersonDetailsToolStripMenuItem_Click;
            listInternationalLicesnseApplicationsToolStripMenuItem.Click += showLicenseDetailsToolStripMenuItem_Click;

            dgvInternationalLicenses.ContextMenuStrip = cmsApplications;
        }

        private async void fmListInternationalLicesnseApplications_Load(object? sender, EventArgs e)
        {
            dgvInternationalLicenses.ReadOnly = true;
            dgvInternationalLicenses.MultiSelect = false;
            dgvInternationalLicenses.AllowUserToAddRows = false;
            dgvInternationalLicenses.AllowUserToDeleteRows = false;
            dgvInternationalLicenses.AutoGenerateColumns = true;
            dgvInternationalLicenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInternationalLicenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cbFilterBy.Items.Clear();
            cbFilterBy.Items.AddRange(new object[]
            {
                "None", "International License ID", "Application ID",
                "Driver ID", "Local License ID", "Status"
            });

            cbIsReleased.Items.Clear();
            cbIsReleased.Items.AddRange(new object[] { "All", "Active", "Inactive" });

            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbIsReleased.DropDownStyle = ComboBoxStyle.DropDownList;

            cbFilterBy.SelectedIndex = 0;
            cbIsReleased.SelectedIndex = 0;

            await LoadLicensesAsync();
        }

        private async Task LoadLicensesAsync()
        {
            UseWaitCursor = true;

            try
            {
                var result = await _licenseService.GetAllAsync();

                if (result == null)
                {
                    MessageBox.Show("Failed to load international license records. Please try again.", "International Licenses Loading Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _licenses = result;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) UseWaitCursor = false;
            }
        }

        private void ApplyFilter()
        {
            string filter = cbFilterBy.Text;
            string value = txtFilterValue.Text.Trim();
            IEnumerable<InternationalLicenseDTO> query = _licenses;

            if (filter == "Status")
            {
                if (cbIsReleased.Text == "Active")
                    query = query.Where(x => x.IsActive && x.ExpirationDate > DateTime.Now);
                else if (cbIsReleased.Text == "Inactive")
                    query = query.Where(x => !x.IsActive || x.ExpirationDate <= DateTime.Now);
            }
            else if (!string.IsNullOrWhiteSpace(value))
            {
                query = filter switch
                {
                    "International License ID" => query.Where(x => x.InternationalLicenseId.ToString().StartsWith(value)),
                    "Application ID" => query.Where(x => x.ApplicationId.ToString().StartsWith(value)),
                    "Driver ID" => query.Where(x => x.DriverId.ToString().StartsWith(value)),
                    "Local License ID" => query.Where(x => x.IssuedUsingLocalLicenseId.ToString().StartsWith(value)),
                    _ => query
                };
            }

            dgvInternationalLicenses.DataSource = null;
            dgvInternationalLicenses.DataSource = query.ToList();

            SetColumnHeader("InternationalLicenseId", "International License ID");
            SetColumnHeader("ApplicationId", "Application ID");
            SetColumnHeader("DriverId", "Driver ID");
            SetColumnHeader("IssuedUsingLocalLicenseId", "Local License ID");
            SetColumnHeader("IssueDate", "Issue Date");
            SetColumnHeader("ExpirationDate", "Expiration Date");
            SetColumnHeader("IsActive", "Active");
            SetColumnHeader("PaidFees", "Fees");
            SetColumnHeader("CreatedByUserId", "Created By");

            if (dgvInternationalLicenses.Columns.Contains("IssueDate"))
                dgvInternationalLicenses.Columns["IssueDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

            if (dgvInternationalLicenses.Columns.Contains("ExpirationDate"))
                dgvInternationalLicenses.Columns["ExpirationDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

            if (dgvInternationalLicenses.Columns.Contains("PaidFees"))
                dgvInternationalLicenses.Columns["PaidFees"]!.DefaultCellStyle.Format = "N2";

            labRecordsCount.Text = $"Records: {dgvInternationalLicenses.Rows.Count}";
        }

        private void SetColumnHeader(string name, string header)
        {
            if (dgvInternationalLicenses.Columns.Contains(name))
                dgvInternationalLicenses.Columns[name]!.HeaderText = header;
        }

        private InternationalLicenseDTO? GetSelectedLicense()
        {
            return dgvInternationalLicenses.CurrentRow?.DataBoundItem as InternationalLicenseDTO;
        }

        private void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool statusFilter = cbFilterBy.Text == "Status";

            cbIsReleased.Visible = statusFilter;
            txtFilterValue.Visible = !statusFilter && cbFilterBy.Text != "None";

            txtFilterValue.Clear();
            ApplyFilter();
        }

        private void cbIsReleased_SelectedIndexChanged(object? sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void txtFilterValue_TextChanged(object? sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void txtFilterValue_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!txtFilterValue.Visible) return;

            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void cmsApplications_Opening(object? sender, CancelEventArgs e)
        {
            if (GetSelectedLicense() == null) e.Cancel = true;
        }

        private void dgvInternationalLicenses_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            dgvInternationalLicenses.ClearSelection();
            dgvInternationalLicenses.CurrentCell = dgvInternationalLicenses.Rows[e.RowIndex].Cells[e.ColumnIndex];
            dgvInternationalLicenses.Rows[e.RowIndex].Selected = true;
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var license = GetSelectedLicense();
            if (license == null) return;

            using var form = new fmShowInternationalLicenseInfo(license.InternationalLicenseId);
            form.ShowDialog(this);
        }

        private async void showPersonDetailsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var license = GetSelectedLicense();
            if (license == null) return;

            try
            {
                var driver = await _driverService.GetDriverByIDAsync(license.DriverId);

                if (driver == null)
                {
                    MessageBox.Show("No driver record was found for the specified information.", "Driver Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                }

                using var form = new fmShowDetails(driver.PersonId);
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var license = GetSelectedLicense();
            if (license == null) return;

            try
            {
                var driver = await _driverService.GetDriverByIDAsync(license.DriverId);

                if (driver == null)
                {
                    MessageBox.Show("No driver record was found for the specified information.", "Driver Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning); return;
                }

                using var form = new fmShowPersonLicenseHistory(driver.PersonId);
                form.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}", "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnNewApplication_Click(object? sender, EventArgs e)
        {
            using var form = new fmNewInternationalLicenseApplication();
            form.ShowDialog(this);

            if (form.IssuedInternationalLicenseID > 0)
                await LoadLicensesAsync();
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
