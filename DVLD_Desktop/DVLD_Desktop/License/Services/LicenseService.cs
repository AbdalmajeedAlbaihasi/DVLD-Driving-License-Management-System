
using DVLDShared.DTOs;
using DVLDShared.DTOs.Drivers;
using DVLDShared.DTOs.Licenses;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.License.Services
{
    public class LicenseService
    {
        private readonly LicenseApiService _apiService = new LicenseApiService();

        public string LastError => _apiService.LastError;

        public async Task<SuccessMessageResponseIdDTO?> IssueLicenseForTheFirstTimeAsync(IssueFirstTimeLicenseDTO dto)
        {
            if (dto == null || dto.LocalDrivingLicenseApplicationId <= 0 || dto.CreatedByUserId <= 0) return null;
            if (dto.Notes?.Length > 500) return null;

            return await _apiService.IssueLicenseForTheFirstTimeAsync(dto);
        }

        public async Task<LicenseInfoDTO?> GetLicenseInfoByIDAsync(int licenseID)
        {
            return await _apiService.GetLicenseInfoByIDAsync(licenseID);
        }

        public async Task<LicenseInfoDTO?> GetLicenseInfoByApplicationIDAsync(int applicationID)
        {
            return await _apiService.GetLicenseInfoByApplicationIDAsync(applicationID);
        }

        public async Task<DriverInfoDTO?> GetDriverInfoByIDAsync(int driverID)
        {
            return await _apiService.GetDriverInfoByIDAsync(driverID);
        }

        public async Task<bool?> IsLicenseDetainedAsync(int licenseID)
        {
            return await _apiService.IsLicenseDetainedAsync(licenseID);
        }
    }
}
