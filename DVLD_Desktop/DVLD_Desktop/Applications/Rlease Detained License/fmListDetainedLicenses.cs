
using DVLD_Desktop_Net8.License;
using DVLD_Desktop_Net8.License.Detain_License;
using DVLD_Desktop_Net8.License.Detain_License.Services;
using DVLD_Desktop_Net8.License.Local_Licenses;
using DVLDShared.DTOs.DetainedLicenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.Applications.Rlease_Detained_License
{
    public partial class fmListDetainedLicenses : Form
    {
        private readonly DetainedLicenseService _detainedService = new DetainedLicenseService();
        private List<DetainedLicenseDTO> _detainedLicenses = new();

        public fmListDetainedLicenses()
        {
            InitializeComponent();

            Load += fmListDetainedLicenses_Load;
            btnClose.Click += btnClose_Click;
            btnDetainLicense.Click += btnDetainLicense_Click;
            btnReleaseDetainedLicense.Click += btnReleaseDetainedLicense_Click;

            cbFilterBy.SelectedIndexChanged += cbFilterBy_SelectedIndexChanged;
            cbIsReleased.SelectedIndexChanged += cbIsReleased_SelectedIndexChanged;
            txtFilterValue.TextChanged += txtFilterValue_TextChanged;
            txtFilterValue.KeyPress += txtFilterValue_KeyPress;

            dgvDetainedLicenses.CellMouseDown += dgvDetainedLicenses_CellMouseDown;
            dgvDetainedLicenses.CellDoubleClick += dgvDetainedLicenses_CellDoubleClick;
            cmsApplications.Opening += cmsApplications_Opening;

            PesonDetailsToolStripMenuItem.Click += PesonDetailsToolStripMenuItem_Click;
            showDetailsToolStripMenuItem.Click += showDetailsToolStripMenuItem_Click;
            showPersonLicenseHistoryToolStripMenuItem.Click += showPersonLicenseHistoryToolStripMenuItem_Click;
            releaseDetainedLicenseToolStripMenuItem.Click += releaseDetainedLicenseToolStripMenuItem_Click;

            dgvDetainedLicenses.ContextMenuStrip = cmsApplications;
        }

        private async void fmListDetainedLicenses_Load(object? sender, EventArgs e)
        {
            dgvDetainedLicenses.ReadOnly = true;
            dgvDetainedLicenses.MultiSelect = false;
            dgvDetainedLicenses.AllowUserToAddRows = false;
            dgvDetainedLicenses.AllowUserToDeleteRows = false;
            dgvDetainedLicenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetainedLicenses.AutoGenerateColumns = true;
            dgvDetainedLicenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            cbFilterBy.Items.Clear();
            cbFilterBy.Items.AddRange(new object[]
            {
                "None", "Detain ID", "License ID", "Driver ID",
                "Person ID", "National No", "Full Name", "Is Released"
            });

            cbIsReleased.Items.Clear();
            cbIsReleased.Items.AddRange(new object[] { "All", "Yes", "No" });

            cbFilterBy.DropDownStyle = ComboBoxStyle.DropDownList;
            cbIsReleased.DropDownStyle = ComboBoxStyle.DropDownList;
            cbFilterBy.SelectedIndex = 0;
            cbIsReleased.SelectedIndex = 0;

            await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            UseWaitCursor = true;

            try
            {
                var result = await _detainedService.GetAllAsync();

                if (result == null)
                {
                    string message = string.IsNullOrWhiteSpace(_detainedService.LastError)
                        ? "Unable to load detained licenses."
                        : _detainedService.LastError;

                    MessageBox.Show(message, "Detained Licenses Loading Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _detainedLicenses = result;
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

            IEnumerable<DetainedLicenseDTO> query = _detainedLicenses;

            if (filter == "Is Released")
            {
                if (cbIsReleased.Text == "Yes")
                    query = query.Where(x => x.IsReleased);
                else if (cbIsReleased.Text == "No")
                    query = query.Where(x => !x.IsReleased);
            }
            else if (!string.IsNullOrWhiteSpace(value))
            {
                query = filter switch
                {
                    "Detain ID" => query.Where(x => x.DetainId.ToString().StartsWith(value)),
                    "License ID" => query.Where(x => x.LicenseId.ToString().StartsWith(value)),
                    "Driver ID" => query.Where(x => x.DriverId.ToString().StartsWith(value)),
                    "Person ID" => query.Where(x => x.PersonId.ToString().StartsWith(value)),
                    "National No" => query.Where(x => x.NationalNo.Contains(value, StringComparison.OrdinalIgnoreCase)),
                    "Full Name" => query.Where(x => x.FullName.Contains(value, StringComparison.OrdinalIgnoreCase)),
                    _ => query
                };
            }

            dgvDetainedLicenses.DataSource = null;
            dgvDetainedLicenses.DataSource = query.ToList();

            FormatColumns();
            lblTotalRecords.Text = $"Records: {dgvDetainedLicenses.Rows.Count}";
        }

        private void FormatColumns()
        {
            SetColumnHeader("DetainId", "Detain ID");
            SetColumnHeader("LicenseId", "License ID");
            SetColumnHeader("DriverId", "Driver ID");
            SetColumnHeader("PersonId", "Person ID");
            SetColumnHeader("NationalNo", "National No");
            SetColumnHeader("FullName", "Full Name");
            SetColumnHeader("DetainDate", "Detain Date");
            SetColumnHeader("FineFees", "Fine Fees");
            SetColumnHeader("CreatedByUserId", "Created By");
            SetColumnHeader("IsReleased", "Released");
            SetColumnHeader("ReleaseDate", "Release Date");
            SetColumnHeader("ReleasedByUserId", "Released By");
            SetColumnHeader("ReleaseApplicationId", "Release App ID");

            if (dgvDetainedLicenses.Columns.Contains("DetainDate"))
                dgvDetainedLicenses.Columns["DetainDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

            if (dgvDetainedLicenses.Columns.Contains("ReleaseDate"))
                dgvDetainedLicenses.Columns["ReleaseDate"]!.DefaultCellStyle.Format = "dd/MM/yyyy";

            if (dgvDetainedLicenses.Columns.Contains("FineFees"))
                dgvDetainedLicenses.Columns["FineFees"]!.DefaultCellStyle.Format = "N2";
        }

        private void SetColumnHeader(string columnName, string title)
        {
            if (dgvDetainedLicenses.Columns.Contains(columnName))
                dgvDetainedLicenses.Columns[columnName]!.HeaderText = title;
        }

        private DetainedLicenseDTO? GetSelectedDetention()
        {
            return dgvDetainedLicenses.CurrentRow?.DataBoundItem as DetainedLicenseDTO;
        }

        private void cmsApplications_Opening(object? sender, CancelEventArgs e)
        {
            var record = GetSelectedDetention();

            if (record == null)
            {
                e.Cancel = true;
                return;
            }

            PesonDetailsToolStripMenuItem.Enabled = record.PersonId > 0;
            showDetailsToolStripMenuItem.Enabled = record.LicenseId > 0;
            showPersonLicenseHistoryToolStripMenuItem.Enabled = record.PersonId > 0;
            releaseDetainedLicenseToolStripMenuItem.Enabled = !record.IsReleased;
        }

        private void dgvDetainedLicenses_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            dgvDetainedLicenses.ClearSelection();
            dgvDetainedLicenses.CurrentCell = dgvDetainedLicenses.Rows[e.RowIndex].Cells[e.ColumnIndex];
            dgvDetainedLicenses.Rows[e.RowIndex].Selected = true;
        }

        private void dgvDetainedLicenses_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            ShowLicenseDetails();
        }

        private void ShowLicenseDetails()
        {
            var record = GetSelectedDetention();
            if (record == null) return;

            using var form = new fmShowLicenseInfo(record.LicenseId);
            form.ShowDialog(this);
        }

        private void showDetailsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            ShowLicenseDetails();
        }

        private void PesonDetailsToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var record = GetSelectedDetention();
            if (record == null || record.PersonId <= 0) return;

            using var form = new fmShowDetails(record.PersonId);
            form.ShowDialog(this);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var record = GetSelectedDetention();
            if (record == null || record.PersonId <= 0) return;

            using var form = new fmShowPersonLicenseHistory(record.PersonId);
            form.ShowDialog(this);
        }

        private async void releaseDetainedLicenseToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var record = GetSelectedDetention();
            if (record == null) return;

            await OpenReleaseFormAsync(record);
        }

        private async void btnReleaseDetainedLicense_Click(object? sender, EventArgs e)
        {
            await OpenReleaseFormAsync(GetSelectedDetention());
        }

        private async Task OpenReleaseFormAsync(DetainedLicenseDTO? record)
        {
            if (record?.IsReleased == true)
            {
                MessageBox.Show("This detention record has already been released.",
                    "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var form = record == null
                ? new fmReleaseDetainedLicenseApplication()
                : new fmReleaseDetainedLicenseApplication(record.LicenseId, record.DetainId);

            form.ShowDialog(this);

            if (form.ReleasedApplicationID > 0)
                await LoadDataAsync();
        }

        private async void btnDetainLicense_Click(object? sender, EventArgs e)
        {
            using var form = new fmDetainLicenseApplication();
            form.ShowDialog(this);

            if (form.DetainID > 0)
                await LoadDataAsync();
        }

        private void cbFilterBy_SelectedIndexChanged(object? sender, EventArgs e)
        {
            bool releasedFilter = cbFilterBy.Text == "Is Released";

            cbIsReleased.Visible = releasedFilter;
            txtFilterValue.Visible = !releasedFilter && cbFilterBy.Text != "None";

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
            bool numericFilter = cbFilterBy.Text == "Detain ID" ||
                                 cbFilterBy.Text == "License ID" ||
                                 cbFilterBy.Text == "Driver ID" ||
                                 cbFilterBy.Text == "Person ID";

            if (numericFilter && !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                e.Handled = true;
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }
    }
}
