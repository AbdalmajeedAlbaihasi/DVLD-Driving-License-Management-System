
using DVLDDataAccess;
using DVLDShared.DTOs;
using DVLDShared.DTOs.InternationalLicenses;

namespace DVLDBusiness
{
    public class clsInternationalLicenseBusiness
    {
        private readonly clsInternationalLicenseDataAccess _dataAccess;

        public clsInternationalLicenseBusiness(
            clsInternationalLicenseDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<InternationalLicenseDTO?>
            GetInternationalLicenseInfoByIDAsync(int internationalLicenseID)
        {
            if (internationalLicenseID <= 0)
                return null;

            return await _dataAccess
                .GetInternationalLicenseInfoByIDAsync(internationalLicenseID);
        }

        public async Task<List<InternationalLicenseDTO>>
            GetAllInternationalLicensesAsync()
        {
            return await _dataAccess.GetAllInternationalLicensesAsync();
        }

        public async Task<int> GetActiveInternationalLicenseIDByDriverIDAsync(
            int driverID)
        {
            if (driverID <= 0)
                return -1;

            return await _dataAccess
                .GetActiveInternationalLicenseIDByDriverIDAsync(driverID);
        }

        public async Task<SuccessMessageResponseIdDTO>
            IssueInternationalLicenseAsync(IssueInternationalLicenseDTO dto)
        {
            if (dto == null)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid international license data.", -1);

            if (dto.LocalLicenseId <= 0)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid Local License ID.", -1);

            if (dto.CreatedByUserId <= 0)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid User ID.", -1);

            var result = await _dataAccess
                .IssueInternationalLicenseAsync(dto);

            return new SuccessMessageResponseIdDTO(
                result.Success,
                result.Message,
                result.ID);
        }
    }
}
