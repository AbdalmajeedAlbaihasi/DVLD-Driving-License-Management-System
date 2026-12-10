
using DVLDShared.DTOs.Drivers;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DVLD_Desktop_Net8.Drivers.Services
{
    public class DriverService
    {
        private readonly DriverApiService _apiService = new DriverApiService();

        public async Task<List<DriverListDTO>?> GetAllDriversAsync()
        {
            return await _apiService.GetAllDriversAsync();
        }

        public async Task<DriverInfoDTO?> GetDriverByIDAsync(int driverID)
        {
            return await _apiService.GetDriverByIDAsync(driverID);
        }

        public async Task<DriverInfoDTO?> GetDriverByPersonIDAsync(int personID)
        {
            return await _apiService.GetDriverByPersonIDAsync(personID);
        }

        public async Task<List<LocalLicenseHistoryDTO>?> GetLocalLicensesAsync(int driverID)
        {
            return await _apiService.GetLocalLicensesAsync(driverID);
        }

        public async Task<List<InternationalLicenseHistoryDTO>?> GetInternationalLicensesAsync(int driverID)
        {
            return await _apiService.GetInternationalLicensesAsync(driverID);
        }
    }
}
