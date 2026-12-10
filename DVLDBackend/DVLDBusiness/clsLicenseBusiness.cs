
using DVLDDataAccess;
using DVLDShared.DTOs;
using DVLDShared.DTOs.Licenses;

namespace DVLDBusiness
{
    public class clsLicenseBusiness
    {
        private readonly clsLicenseDataAccess _dataAccess;

        public clsLicenseBusiness(clsLicenseDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<LicenseInfoDTO?> GetLicenseInfoByIDAsync(
            int licenseID)
        {
            if (licenseID <= 0)
                return null;

            return await _dataAccess.GetLicenseInfoByIDAsync(licenseID);
        }

        public async Task<int> GetActiveLicenseIDByPersonIDAsync(
            int personID, int licenseClassID)
        {
            if (personID <= 0 || licenseClassID <= 0)
                return -1;

            return await _dataAccess.GetActiveLicenseIDByPersonIDAsync(
                personID, licenseClassID);
        }

        public async Task<SuccessMessageResponseIdDTO>
            IssueLicenseForTheFirstTimeAsync(IssueFirstTimeLicenseDTO dto)
        {
            if (dto == null)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid license data.", -1);

            if (dto.LocalDrivingLicenseApplicationId <= 0)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid Local Driving License Application ID.", -1);

            if (dto.CreatedByUserId <= 0)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid User ID.", -1);

            if (dto.Notes?.Length > 500)
                return new SuccessMessageResponseIdDTO(
                    false, "Notes cannot exceed 500 characters.", -1);

            var result = await _dataAccess
                .IssueLicenseForTheFirstTimeAsync(dto);

            return new SuccessMessageResponseIdDTO(
                result.Success, result.Message, result.ID);
        }


        public async Task<List<LicenseInfoDTO>> GetAllLicensesAsync()
        {
            return await _dataAccess.GetAllLicensesAsync();
        }

        public async Task<LicenseInfoDTO?>
            GetLicenseInfoByApplicationIDAsync(int applicationID)
        {
            if (applicationID <= 0)
                return null;

            return await _dataAccess
                .GetLicenseInfoByApplicationIDAsync(applicationID);
        }

    }
}
