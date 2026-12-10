
using DVLDShared.DTOs.LicenseReplacement;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Applications.ReplaceLostOrDamagedLicense.Services
{
    public class LicenseReplacementService
    {
        private readonly LicenseReplacementApiService _apiService = new LicenseReplacementApiService();

        public string LastError => _apiService.LastError;

        public async Task<ReplaceLicensePreviewDTO?> GetReplacementPreviewAsync(int oldLicenseID, byte issueReason)
        {
            if (oldLicenseID <= 0 || (issueReason != 3 && issueReason != 4))
                return null;

            return await _apiService.GetReplacementPreviewAsync(oldLicenseID, issueReason);
        }

        public async Task<ReplaceLicenseResultDTO?> ReplaceLicenseAsync(int oldLicenseID, byte issueReason, int createdByUserID)
        {
            if (oldLicenseID <= 0 || createdByUserID <= 0)
                return null;

            if (issueReason != 3 && issueReason != 4)
                return null;

            var dto = new ReplaceLicenseDTO
            {
                OldLicenseId = oldLicenseID,
                IssueReason = issueReason,
                CreatedByUserId = createdByUserID
            };

            return await _apiService.ReplaceLicenseAsync(dto);
        }
    }
}
