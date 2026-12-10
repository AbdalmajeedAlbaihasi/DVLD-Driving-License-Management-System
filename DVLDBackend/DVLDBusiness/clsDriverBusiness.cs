
using DVLDDataAccess;
using DVLDShared.DTOs.Drivers;

namespace DVLDBusiness
{
    public class clsDriverBusiness
    {
        private readonly clsDriverDataAccess _dataAccess;

        public clsDriverBusiness(clsDriverDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<List<DriverListDTO>> GetAllDriversAsync()
        {
            return await _dataAccess.GetAllDriversAsync();
        }

        public async Task<DriverInfoDTO?> GetDriverInfoByDriverIDAsync(
            int driverID)
        {
            if (driverID <= 0)
                return null;

            return await _dataAccess.GetDriverInfoByDriverIDAsync(
                driverID);
        }

        public async Task<DriverInfoDTO?> GetDriverInfoByPersonIDAsync(
            int personID)
        {
            if (personID <= 0)
                return null;

            return await _dataAccess.GetDriverInfoByPersonIDAsync(
                personID);
        }

        public async Task<List<LocalLicenseHistoryDTO>>
            GetDriverLicensesAsync(int driverID)
        {
            if (driverID <= 0)
                return new List<LocalLicenseHistoryDTO>();

            return await _dataAccess.GetDriverLicensesAsync(driverID);
        }

        public async Task<List<InternationalLicenseHistoryDTO>>
            GetDriverInternationalLicensesAsync(int driverID)
        {
            if (driverID <= 0)
                return new List<InternationalLicenseHistoryDTO>();

            return await _dataAccess
                .GetDriverInternationalLicensesAsync(driverID);
        }
    }
}
