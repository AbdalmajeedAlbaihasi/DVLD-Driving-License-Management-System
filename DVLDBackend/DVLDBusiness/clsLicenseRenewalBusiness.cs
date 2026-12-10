
using DVLDDataAccess;
using DVLDShared.DTOs.LicenseRenewal;

namespace DVLDBusiness
{
    public class clsLicenseRenewalBusiness
    {
        private readonly clsLicenseRenewalDataAccess _dataAccess;

        public clsLicenseRenewalBusiness(
            clsLicenseRenewalDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<RenewLicensePreviewDTO?>
            GetRenewLicensePreviewAsync(int oldLicenseID)
        {
            if (oldLicenseID <= 0)
                return null;

            return await _dataAccess.GetRenewLicensePreviewAsync(
                oldLicenseID);
        }

        public async Task<RenewDrivingLicenseResultDTO>
            RenewDrivingLicenseAsync(RenewDrivingLicenseDTO dto)
        {
            if (dto == null)
                return Failed("Invalid renewal data.");

            if (dto.OldLicenseId <= 0)
                return Failed("Invalid Old License ID.");

            if (dto.CreatedByUserId <= 0)
                return Failed("Invalid User ID.");

            if (dto.Notes?.Trim().Length > 500)
                return Failed("Notes cannot exceed 500 characters.");

            return await _dataAccess.RenewDrivingLicenseAsync(dto);
        }

        private RenewDrivingLicenseResultDTO Failed(string message)
        {
            return new RenewDrivingLicenseResultDTO(
                false,
                message,
                -1,
                -1,
                -1,
                0,
                0);
        }
    }
}
