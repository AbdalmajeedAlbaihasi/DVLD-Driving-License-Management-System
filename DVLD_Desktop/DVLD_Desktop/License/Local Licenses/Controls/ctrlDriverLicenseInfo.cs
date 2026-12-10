
using DVLD_Desktop_Net8.License.Services;
using DVLD_Desktop_Net8.License_Classes.Services;
using DVLD_Desktop_Net8.People.Services;
using DVLDShared.DTOs.Licenses;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.License.Local_Licenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private readonly LicenseService _licenseService = new LicenseService();
        private readonly PeopleService _peopleService = new PeopleService();
        private readonly LicenseClassesService _licenseClassesService = new LicenseClassesService();

        private readonly Image? _defaultImage;
        private Image? _loadedImage;

        public LicenseInfoDTO? CurrentLicense { get; private set; }
        public int LicenseID => CurrentLicense?.LicenseId ?? -1;
        public int DriverID => CurrentLicense?.DriverId ?? -1;

        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
            _defaultImage = pbPersonImage.Image;
            ResetData();
        }

        public async Task<bool> LoadData(int licenseID)
        {
            ResetData();
            if (licenseID <= 0) return false;

            try
            {
                var license = await _licenseService.GetLicenseInfoByIDAsync(licenseID);

                if (license == null)
                {
                    MessageBox.Show("License was not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var driver = await _licenseService.GetDriverInfoByIDAsync(license.DriverId);

                if (driver == null)
                {
                    MessageBox.Show("Driver information was not found.", "Driver Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var person = await _peopleService.GetPersonByPersonId(driver.PersonId);

                if (person == null)
                {
                    MessageBox.Show("Person information was not found.", "Person Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var classes = await _licenseClassesService.GetAllLicenseClassesNameAsync();
                string? className = classes?.FirstOrDefault(x => x.LicenseClassId == license.LicenseClass)?.ClassName;
                bool? isDetained = await _licenseService.IsLicenseDetainedAsync(license.LicenseId);

                CurrentLicense = license;

                lblLicenseID.Text = license.LicenseId.ToString();
                lblClass.Text = className ?? $"Class #{license.LicenseClass}";
                lblFullName.Text = string.Join(" ", new[] { person.FirstName, person.SecondName, person.ThirdName, person.LastName }.Where(x => !string.IsNullOrWhiteSpace(x)));
                lblNationalNo.Text = person.NationalNo;
                lblGendor.Text = person.Gendor == 0 ? "Male" : "Female";
                lblDateOfBirth.Text = person.DateOfBirth.ToString("dd/MM/yyyy");
                lblDriverID.Text = license.DriverId.ToString();
                lblIssueDate.Text = license.IssueDate.ToString("dd/MM/yyyy");
                lblExpirationDate.Text = license.ExpirationDate.ToString("dd/MM/yyyy");
                lblIsActive.Text = license.IsActive ? "Yes" : "No";
                lblIsDetained.Text = isDetained.HasValue ? (isDetained.Value ? "Yes" : "No") : "Unknown";
                lblNotes.Text = string.IsNullOrWhiteSpace(license.Notes) ? "No Notes" : license.Notes;
                lblIssueReason.Text = GetIssueReason(license.IssueReason);

                LoadPersonImage(person.ImagePath);
                return true;
            }
            catch (Exception ex)
            {
                ResetData();
                MessageBox.Show(
                    $"Unable to load license information.\n\nDetails: {ex.Message}",
                    "License Information Loading Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return false;
            }
        }

        private static string GetIssueReason(byte reason)
        {
            return reason switch
            {
                1 => "First Time",
                2 => "Renew License",
                3 => "Replacement for Damaged",
                4 => "Replacement for Lost",
                _ => "Unknown"
            };
        }

        private void LoadPersonImage(string? imagePath)
        {
            if (string.IsNullOrWhiteSpace(imagePath) || !File.Exists(imagePath)) return;

            try
            {
                using var stream = File.OpenRead(imagePath);
                using var image = Image.FromStream(stream);

                _loadedImage = new Bitmap(image);
                pbPersonImage.Image = _loadedImage;
                pbPersonImage.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch
            {
                pbPersonImage.Image = _defaultImage;
                _loadedImage?.Dispose();
                _loadedImage = null;
            }
        }

        public void ResetData()
        {
            CurrentLicense = null;

            lblLicenseID.Text = "[????]";
            lblClass.Text = "[????]";
            lblFullName.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblGendor.Text = "[????]";
            lblDateOfBirth.Text = "[????]";
            lblDriverID.Text = "[????]";
            lblIssueDate.Text = "[????]";
            lblExpirationDate.Text = "[????]";
            lblIsActive.Text = "[????]";
            lblIsDetained.Text = "[????]";
            lblNotes.Text = "[????]";
            lblIssueReason.Text = "[????]";

            pbPersonImage.Image = _defaultImage;
            _loadedImage?.Dispose();
            _loadedImage = null;
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {
        }
    }
}
