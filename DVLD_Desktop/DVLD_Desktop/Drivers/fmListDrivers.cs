
using DVLD_Desktop_Net8.Drivers.Services;
using DVLD_Desktop_Net8.License;
using DVLDShared.DTOs.Drivers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Desktop_Net8.Applications.International_License;
using DVLD_Desktop_Net8.License.Services;

namespace DVLD_Desktop_Net8.Drivers
{
    public partial class fmListDrivers : Form
    {
        private readonly DriverService _driverService = new DriverService();
        private List<DriverListDTO> _drivers = new();

        public fmListDrivers()
        {
            InitializeComponent();
            issueInternationalLicenseToolStripMenuItem.Click += issueInternationalLicenseToolStripMenuItem_Click;
            Load += fmListDrivers_Load;
            btnClose.Click += btnClose_Click;
            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;

            cmsDrivers.Opening += cmsDrivers_Opening;
            dgvDrivers.CellMouseDown += dgvDrivers_CellMouseDown;

            showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
            showPersonLicenseHistoryToolStripMenuItem.Click += showPersonLicenseHistoryToolStripMenuItem_Click;

            dgvDrivers.ContextMenuStrip = cmsDrivers;
        }

        private async void fmListDrivers_Load(object? sender, EventArgs e)
        {
            dgvDrivers.ReadOnly = true;
            dgvDrivers.MultiSelect = false;
            dgvDrivers.AllowUserToAddRows = false;
            dgvDrivers.AllowUserToDeleteRows = false;
            dgvDrivers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDrivers.AutoGenerateColumns = true;
            dgvDrivers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cbFilterBy.Items.Clear();
            cbFilterBy.Items.AddRange(new object[]
            {
                "None",
                "Driver ID",
                "Person ID",
                "National No",
                "Full Name",
                "Active Licenses"
            });

            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.SelectedIndex = 0;

            await LoadDriversAsync();
        }

        private async Task LoadDriversAsync()
        {
            UseWaitCursor = true;

            try
            {
                var result = await _driverService.GetAllDriversAsync();

                if (result == null)
                {
                    MessageBox.Show("Unable to load drivers.", "Drivers Loading Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _drivers = result;
                ApplyFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            IEnumerable<DriverListDTO> query = _drivers;

            if (!string.IsNullOrWhiteSpace(value))
            {
                query = filter switch
                {
                    "Driver ID" => query.Where(x => x.DriverId.ToString().StartsWith(value)),
                    "Person ID" => query.Where(x => x.PersonId.ToString().StartsWith(value)),
                    "National No" => query.Where(x => (x.NationalNo ?? "").Contains(value, StringComparison.OrdinalIgnoreCase)),
                    "Full Name" => query.Where(x => (x.FullName ?? "").Contains(value, StringComparison.OrdinalIgnoreCase)),
                    "Active Licenses" => query.Where(x => x.NumberOfActiveLicenses.ToString() == value),
                    _ => query
                };
            }

            dgvDrivers.DataSource = null;
            dgvDrivers.DataSource = query.ToList();

            SetColumnHeader("DriverId", "Driver ID");
            SetColumnHeader("PersonId", "Person ID");
            SetColumnHeader("NationalNo", "National No");
            SetColumnHeader("FullName", "Full Name");
            SetColumnHeader("CreatedDate", "Date");
            SetColumnHeader("NumberOfActiveLicenses", "Active Licenses");

            if (dgvDrivers.Columns.Contains("CreatedDate"))
                dgvDrivers.Columns["CreatedDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

            lblTotalRecords.Text = $"Records: {dgvDrivers.Rows.Count}";
        }

        private async void issueInternationalLicenseToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var driver = GetSelectedDriver();
            if (driver == null) return;

            issueInternationalLicenseToolStripMenuItem.Enabled = false;

            try
            {
                var licenses = await _driverService.GetLocalLicensesAsync(driver.DriverId);

                if (licenses == null)
                {
                    MessageBox.Show("Unable to load driver's local licenses.", "Local Licenses Loading Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var licenseService = new LicenseService();
                int localLicenseID = -1;

                foreach (var item in licenses.Where(x => x.IsActive && x.ExpirationDate > DateTime.Now))
                {
                    var details = await licenseService.GetLicenseInfoByIDAsync(item.LicenseId);

                    if (details != null && details.LicenseClass == 3 && details.IssueDate <= DateTime.Now)
                    {
                        localLicenseID = details.LicenseId;
                        break;
                    }
                }

                if (localLicenseID <= 0)
                {
                    MessageBox.Show("The driver does not have a valid Class 3 local license.",
                        "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var form = new fmNewInternationalLicenseApplication(localLicenseID);
                form.ShowDialog(this);

                if (form.IssuedInternationalLicenseID > 0)
                    await LoadDriversAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                issueInternationalLicenseToolStripMenuItem.Enabled = true;
            }
        }

        private void SetColumnHeader(string columnName, string title)
        {
            if (dgvDrivers.Columns.Contains(columnName))
                dgvDrivers.Columns[columnName]!.HeaderText = title;
        }

        private DriverListDTO? GetSelectedDriver()
        {
            return dgvDrivers.CurrentRow?.DataBoundItem as DriverListDTO;
        }

        private void cmsDrivers_Opening(object? sender, CancelEventArgs e)
        {
            var driver = GetSelectedDriver();

            if (driver == null)
            {
                e.Cancel = true;
                return;
            }

            showDetailsToolStripMenuItem.Enabled = true;
            showPersonLicenseHistoryToolStripMenuItem.Enabled = true;
            issueInternationalLicenseToolStripMenuItem.Enabled = true;
        }

        private void dgvDrivers_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            dgvDrivers.ClearSelection();
            dgvDrivers.CurrentCell = dgvDrivers.Rows[e.RowIndex].Cells[e.ColumnIndex];
            dgvDrivers.Rows[e.RowIndex].Selected = true;
        }

        private async void showDetailsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var driver = GetSelectedDriver();

            if (driver == null) return;

            using (var form = new fmShowDetails(driver.PersonId))
            {
                form.ShowDialog(this);
            }

            await LoadDriversAsync();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var driver = GetSelectedDriver();

            if (driver == null) return;

            using var form = new fmShowPersonLicenseHistory(driver.PersonId);
            form.ShowDialog(this);
        }

        private void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            txtFilterValue.Visible = cbFilterBy.Text != "None";
            txtFilterValue.Clear();
            ApplyFilter();
        }

        private void txtFilterValue_TextChanged(object? sender, EventArgs e)
        {
            ApplyFilter();
        }

        private void txtFilterValue_KeyPress(object? sender, KeyPressEventArgs e)
        {
            bool numericFilter = cbFilterBy.Text == "Driver ID" ||
                                 cbFilterBy.Text == "Person ID" ||
                                 cbFilterBy.Text == "Active Licenses";

            if (numericFilter && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
