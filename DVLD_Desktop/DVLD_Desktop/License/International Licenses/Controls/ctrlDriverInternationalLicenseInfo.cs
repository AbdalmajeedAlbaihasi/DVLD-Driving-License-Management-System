
using DVLD_Desktop_Net8.Applications.International_License.Services;
using DVLD_Desktop_Net8.Drivers.Services;
using DVLD_Desktop_Net8.People.Services;
using DVLDShared.DTOs.InternationalLicenses;
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Desktop_Net8.License.International_Licenses.Controls
{
    public partial class ctrlDriverInternationalLicenseInfo : UserControl
    {
        private readonly InternationalLicenseService _licenseService = new InternationalLicenseService();
        private readonly DriverService _driverService = new DriverService();
        private readonly PeopleService _peopleService = new PeopleService();

        private readonly Image? _defaultImage;
        private Image? _loadedImage;

        public InternationalLicenseDTO? CurrentLicense { get; private set; }
        public int InternationalLicenseID => CurrentLicense?.InternationalLicenseId ?? -1;

        public ctrlDriverInternationalLicenseInfo()
        {
            InitializeComponent();
            _defaultImage = pbPersonImage.Image;
            Disposed += (s, e) => _loadedImage?.Dispose();
            ResetData();
        }

        public async Task<bool> LoadData(int internationalLicenseID)
        {
            ResetData();
            if (internationalLicenseID <= 0) return false;

            try
            {
                var license = await _licenseService.GetByIDAsync(internationalLicenseID);

                if (license == null)
                {
                    MessageBox.Show("International license was not found.", "Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var driver = await _driverService.GetDriverByIDAsync(license.DriverId);

                if (driver == null)
                {
                    MessageBox.Show("Driver information was not found.", "Driver Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                var person = await _peopleService.GetPersonByPersonId(driver.PersonId);

                if (person == null)
                {
                    MessageBox.Show("Person information was not found.", "Person Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }

                CurrentLicense = license;

                lblInternationalLicenseID.Text = license.InternationalLicenseId.ToString();
                lblApplicationID.Text = license.ApplicationId.ToString();
                lblLocalLicenseID.Text = license.IssuedUsingLocalLicenseId.ToString();
                lblDriverID.Text = license.DriverId.ToString();
                lblIssueDate.Text = license.IssueDate.ToString("dd/MM/yyyy");
                lblExpirationDate.Text = license.ExpirationDate.ToString("dd/MM/yyyy");
                lblIsActive.Text = license.IsActive && license.ExpirationDate > DateTime.Now ? "Yes" : "No";

                lblFullName.Text = string.Join(" ", new[]
                {
                    person.FirstName, person.SecondName, person.ThirdName, person.LastName
                }.Where(x => !string.IsNullOrWhiteSpace(x)));

                lblNationalNo.Text = person.NationalNo;
                lblGendor.Text = person.Gendor == 0 ? "Male" : "Female";
                lblDateOfBirth.Text = person.DateOfBirth.ToString("dd/MM/yyyy");

                LoadPersonImage(person.ImagePath);
                return true;
            }
            catch (Exception ex)
            {
                ResetData();
                MessageBox.Show(
                    $"Unable to load international license information.\n\nDetails: {ex.Message}",
                    "International License Loading Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void LoadPersonImage(string? path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return;

            try
            {
                using var stream = File.OpenRead(path);
                using var image = Image.FromStream(stream);

                var newImage = new Bitmap(image);
                pbPersonImage.Image = newImage;
                pbPersonImage.SizeMode = PictureBoxSizeMode.Zoom;

                _loadedImage?.Dispose();
                _loadedImage = newImage;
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

            lblInternationalLicenseID.Text = "[????]";
            lblApplicationID.Text = "[????]";
            lblLocalLicenseID.Text = "[????]";
            lblDriverID.Text = "[????]";
            lblIssueDate.Text = "[????]";
            lblExpirationDate.Text = "[????]";
            lblIsActive.Text = "[????]";
            lblFullName.Text = "[????]";
            lblNationalNo.Text = "[????]";
            lblGendor.Text = "[????]";
            lblDateOfBirth.Text = "[????]";

            pbPersonImage.Image = _defaultImage;
            _loadedImage?.Dispose();
            _loadedImage = null;
        }
    }
}
