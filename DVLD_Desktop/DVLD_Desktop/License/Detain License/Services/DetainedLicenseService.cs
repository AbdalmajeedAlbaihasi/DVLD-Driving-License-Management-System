
using DVLDShared.DTOs;
using DVLDShared.DTOs.DetainedLicenses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.License.Detain_License.Services
{
    public class DetainedLicenseService
    {
        private readonly DetainedLicenseApiService _api = new DetainedLicenseApiService();

        public string LastError => _api.LastError;

        public Task<List<DetainedLicenseDTO>?> GetAllAsync()
        {
            return _api.GetAllAsync();
        }

        public Task<DetainedLicenseDTO?> GetByIDAsync(int detainID)
        {
            return _api.GetByIDAsync(detainID);
        }

        public Task<DetainedLicenseDTO?> GetLastByLicenseIDAsync(int licenseID)
        {
            return _api.GetLastByLicenseIDAsync(licenseID);
        }

        public Task<bool?> IsLicenseDetainedAsync(int licenseID)
        {
            return _api.IsLicenseDetainedAsync(licenseID);
        }

        public Task<ReleaseDetainedLicensePreviewDTO?> GetReleasePreviewAsync(int detainID)
        {
            return _api.GetReleasePreviewAsync(detainID);
        }

        public async Task<SuccessMessageResponseIdDTO?> DetainAsync(int licenseID, decimal fineFees, int userID)
        {
            if (licenseID <= 0 || userID <= 0) return null;
            if (fineFees < 0 || fineFees > 214748.3647m || decimal.Round(fineFees, 4) != fineFees) return null;

            var dto = new DetainLicenseDTO
            {
                LicenseId = licenseID,
                FineFees = fineFees,
                CreatedByUserId = userID
            };

            return await _api.DetainAsync(dto);
        }

        public async Task<ReleaseDetainedLicenseResultDTO?> ReleaseAsync(int detainID, int userID)
        {
            if (detainID <= 0 || userID <= 0) return null;

            var dto = new ReleaseDetainedLicenseDTO
            {
                DetainId = detainID,
                ReleasedByUserId = userID
            };

            return await _api.ReleaseAsync(dto);
        }
    }
}
