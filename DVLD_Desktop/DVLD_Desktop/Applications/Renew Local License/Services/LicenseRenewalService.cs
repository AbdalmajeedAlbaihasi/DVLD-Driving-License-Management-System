
using DVLDShared.DTOs.LicenseRenewal;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Applications.Renew_Local_License.Services
{
    public class LicenseRenewalService
    {
        private readonly LicenseRenewalApiService _apiService = new LicenseRenewalApiService();

        public string LastError => _apiService.LastError;

        public async Task<RenewLicensePreviewDTO?> GetRenewalPreviewAsync(int oldLicenseID)
        {
            if (oldLicenseID <= 0) return null;

            return await _apiService.GetRenewalPreviewAsync(oldLicenseID);
        }

        public async Task<RenewDrivingLicenseResultDTO?> RenewLicenseAsync(int oldLicenseID, int createdByUserID, string? notes)
        {
            if (oldLicenseID <= 0 || createdByUserID <= 0) return null;
            if (notes?.Length > 500) return null;

            var dto = new RenewDrivingLicenseDTO
            {
                OldLicenseId = oldLicenseID,
                CreatedByUserId = createdByUserID,
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
            };

            return await _apiService.RenewLicenseAsync(dto);
        }
    }
}
