
using DVLD_Desktop_Net8.Services;
using DVLDShared.DTOs.Drivers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Drivers.Services
{
    public class DriverApiService : BaseApiService
    {
        public async Task<List<DriverListDTO>?> GetAllDriversAsync()
        {
            return await GetAsync<List<DriverListDTO>>("Driver/all");
        }

        public async Task<DriverInfoDTO?> GetDriverByIDAsync(int driverID)
        {
            if (driverID <= 0) return null;

            return await GetAsync<DriverInfoDTO>($"Driver/{driverID}");
        }

        public async Task<DriverInfoDTO?> GetDriverByPersonIDAsync(int personID)
        {
            if (personID <= 0) return null;

            return await GetAsync<DriverInfoDTO>($"Driver/by-person/{personID}");
        }

        public async Task<List<LocalLicenseHistoryDTO>?> GetLocalLicensesAsync(int driverID)
        {
            if (driverID <= 0) return null;

            return await GetAsync<List<LocalLicenseHistoryDTO>>($"Driver/{driverID}/licenses/local");
        }

        public async Task<List<InternationalLicenseHistoryDTO>?> GetInternationalLicensesAsync(int driverID)
        {
            if (driverID <= 0) return null;

            return await GetAsync<List<InternationalLicenseHistoryDTO>>($"Driver/{driverID}/licenses/international");
        }
    }
}
