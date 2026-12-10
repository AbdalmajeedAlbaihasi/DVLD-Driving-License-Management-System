
using DVLD_Desktop_Net8.License.International_Licenses;
using DVLD_Desktop_Net8.Drivers.Services;
using DVLD_Desktop_Net8.License.Local_Licenses;
using DVLDShared.DTOs.Drivers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.License.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private readonly DriverService _driverService = new DriverService();

        private List<LocalLicenseHistoryDTO> _localLicenses = new();
        private List<InternationalLicenseHistoryDTO> _internationalLicenses = new();

        public int DriverID { get; private set; } = -1;

        public ctrlDriverLicenses()
        {
            InitializeComponent();
            InternationalLicenseHistorytoolStripMenuItem.Click += InternationalLicenseHistorytoolStripMenuItem_Click;
            dgvLocalLicensesHistory.ContextMenuStrip = cmsLocalLicenseHistory;
            dgvInternationalLicensesHistory.ContextMenuStrip = cmsInterenationalLicenseHistory;

            showLicenseInfoToolStripMenuItem1.Click += showLicenseInfoToolStripMenuItem1_Click;
            cmsLocalLicenseHistory.Opening += cmsLocalLicenseHistory_Opening;
            cmsInterenationalLicenseHistory.Opening += cmsInterenationalLicenseHistory_Opening;

            dgvLocalLicensesHistory.CellMouseDown += dgvLocalLicensesHistory_CellMouseDown;
            dgvInternationalLicensesHistory.CellMouseDown += dgvInternationalLicensesHistory_CellMouseDown;
            tcDriverLicenses.SelectedIndexChanged += tcDriverLicenses_SelectedIndexChanged;

            ConfigureGrid(dgvLocalLicensesHistory);
            ConfigureGrid(dgvInternationalLicensesHistory);

            ResetData();
        }

        private static void ConfigureGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AutoGenerateColumns = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public async Task<bool> LoadDataByPersonID(int personID)
        {
            ResetData();
            if (personID <= 0) return false;

            try
            {
                var driver = await _driverService.GetDriverByPersonIDAsync(personID);
                if (driver == null) return true;

                return await LoadDataByDriverID(driver.DriverId);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public async Task<bool> LoadDataByDriverID(int driverID)
        {
            ResetData();
            if (driverID <= 0) return false;

            try
            {
                var localTask = _driverService.GetLocalLicensesAsync(driverID);
                var internationalTask = _driverService.GetInternationalLicensesAsync(driverID);

                await Task.WhenAll(localTask, internationalTask);

                var localLicenses = await localTask;
                var internationalLicenses = await internationalTask;

                if (localLicenses == null || internationalLicenses == null)
                {
                    MessageBox.Show("Unable to load license history.", "License History Loading Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                DriverID = driverID;
                _localLicenses = localLicenses;
                _internationalLicenses = internationalLicenses;

                dgvLocalLicensesHistory.DataSource = _localLicenses.ToList();
                dgvInternationalLicensesHistory.DataSource = _internationalLicenses.ToList();

                FormatColumns();
                UpdateRecordsCount();

                return true;
            }
            catch (Exception ex)
            {
                ResetData();
                MessageBox.Show($"An unexpected error occurred while processing your request.\n\nDetails: {ex.Message}",
                    "Operation Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void FormatColumns()
        {
            SetHeader(dgvLocalLicensesHistory, "LicenseId", "License ID");
            SetHeader(dgvLocalLicensesHistory, "ApplicationId", "Application ID");
            SetHeader(dgvLocalLicensesHistory, "ClassName", "Class Name");
            SetHeader(dgvLocalLicensesHistory, "IssueDate", "Issue Date");
            SetHeader(dgvLocalLicensesHistory, "ExpirationDate", "Expiration Date");
            SetHeader(dgvLocalLicensesHistory, "IsActive", "Active");

            SetHeader(dgvInternationalLicensesHistory, "InternationalLicenseId", "International ID");
            SetHeader(dgvInternationalLicensesHistory, "ApplicationId", "Application ID");
            SetHeader(dgvInternationalLicensesHistory, "IssuedUsingLocalLicenseId", "Local License ID");
            SetHeader(dgvInternationalLicensesHistory, "IssueDate", "Issue Date");
            SetHeader(dgvInternationalLicensesHistory, "ExpirationDate", "Expiration Date");
            SetHeader(dgvInternationalLicensesHistory, "IsActive", "Active");

            FormatDateColumns(dgvLocalLicensesHistory);
            FormatDateColumns(dgvInternationalLicensesHistory);
        }

        private static void SetHeader(DataGridView grid, string name, string header)
        {
            if (grid.Columns.Contains(name))
                grid.Columns[name]!.HeaderText = header;
        }

        private static void FormatDateColumns(DataGridView grid)
        {
            foreach (string name in new[] { "IssueDate", "ExpirationDate" })
            {
                if (grid.Columns.Contains(name))
                    grid.Columns[name]!.DefaultCellStyle.Format = "dd/MM/yyyy";
            }
        }

        private void UpdateRecordsCount()
        {
            int count = tcDriverLicenses.SelectedTab == tpLocalLicenses
                ? _localLicenses.Count
                : _internationalLicenses.Count;

            lblTotalRecords.Text = $"Records: {count}";
        }

        private LocalLicenseHistoryDTO? GetSelectedLocalLicense()
        {
            return dgvLocalLicensesHistory.CurrentRow?.DataBoundItem as LocalLicenseHistoryDTO;
        }

        private void cmsLocalLicenseHistory_Opening(object? sender, CancelEventArgs e)
        {
            if (GetSelectedLocalLicense() == null) e.Cancel = true;
        }

        private void cmsInterenationalLicenseHistory_Opening(object? sender, CancelEventArgs e)
        {
            bool hasLicense = dgvInternationalLicensesHistory.CurrentRow?.DataBoundItem is InternationalLicenseHistoryDTO;

            InternationalLicenseHistorytoolStripMenuItem.Enabled = hasLicense;
            e.Cancel = !hasLicense;
        }

        private void InternationalLicenseHistorytoolStripMenuItem_Click(object? sender, EventArgs e)
        {
            var license = dgvInternationalLicensesHistory.CurrentRow?.DataBoundItem as InternationalLicenseHistoryDTO;
            if (license == null) return;

            using var form = new fmShowInternationalLicenseInfo(license.InternationalLicenseId);
            form.ShowDialog(this);
        }

        private void showLicenseInfoToolStripMenuItem1_Click(object? sender, EventArgs e)
        {
            var license = GetSelectedLocalLicense();
            if (license == null) return;

            using var form = new fmShowLicenseInfo(license.LicenseId);
            form.ShowDialog(this);
        }

        private void dgvLocalLicensesHistory_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            SelectRowOnRightClick(dgvLocalLicensesHistory, e);
        }

        private void dgvInternationalLicensesHistory_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            SelectRowOnRightClick(dgvInternationalLicensesHistory, e);
        }

        private static void SelectRowOnRightClick(DataGridView grid, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button != MouseButtons.Right || e.RowIndex < 0 || e.ColumnIndex < 0) return;

            grid.ClearSelection();
            grid.CurrentCell = grid.Rows[e.RowIndex].Cells[e.ColumnIndex];
            grid.Rows[e.RowIndex].Selected = true;
        }

        private void tcDriverLicenses_SelectedIndexChanged(object? sender, EventArgs e)
        {
            UpdateRecordsCount();
        }

        public void ResetData()
        {
            DriverID = -1;

            _localLicenses = new();
            _internationalLicenses = new();

            dgvLocalLicensesHistory.DataSource = null;
            dgvInternationalLicensesHistory.DataSource = null;

            UpdateRecordsCount();
        }

        private void ctrlDriverLicenses_Load(object sender, EventArgs e)
        {
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {
        }

        private void dgvInternationalLicensesHistory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void InternationalLicenseHistorytoolStripMenuItem_Click_1(object sender, EventArgs e)
        {
        }
    }
}
