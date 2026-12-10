
using DVLDShared.DTOs;
using DVLDShared.DTOs.InternationalLicenses;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Applications.International_License.Services
{
    public class InternationalLicenseService
    {
        private readonly InternationalLicenseApiService _api = new InternationalLicenseApiService();

        public string LastError => _api.LastError;

        public async Task<List<InternationalLicenseDTO>?> GetAllAsync()
        {
            return await _api.GetAllAsync();
        }

        public async Task<InternationalLicenseDTO?> GetByIDAsync(int id)
        {
            return await _api.GetByIDAsync(id);
        }

        public async Task<int> GetActiveLicenseIDByDriverIDAsync(int driverID)
        {
            return await _api.GetActiveLicenseIDByDriverIDAsync(driverID);
        }

        public async Task<SuccessMessageResponseIdDTO?> IssueAsync(int localLicenseID, int createdByUserID)
        {
            if (localLicenseID <= 0 || createdByUserID <= 0) return null;

            var dto = new IssueInternationalLicenseDTO(localLicenseID, createdByUserID);
            return await _api.IssueAsync(dto);
        }
    }
}
