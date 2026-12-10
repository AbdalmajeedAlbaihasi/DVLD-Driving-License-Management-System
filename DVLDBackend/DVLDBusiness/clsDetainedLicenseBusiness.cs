
using DVLDDataAccess;
using DVLDShared.DTOs;
using DVLDShared.DTOs.DetainedLicenses;

namespace DVLDBusiness
{
    public class clsDetainedLicenseBusiness
    {
        private readonly clsDetainedLicenseDataAccess _dataAccess;

        public clsDetainedLicenseBusiness(
            clsDetainedLicenseDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<List<DetainedLicenseDTO>>
            GetAllDetainedLicensesAsync()
        {
            return await _dataAccess.GetAllDetainedLicensesAsync();
        }

        public async Task<DetainedLicenseDTO?>
            GetDetainedLicenseByIDAsync(int detainID)
        {
            if (detainID <= 0)
                return null;

            return await _dataAccess.GetDetainedLicenseByIDAsync(
                detainID);
        }

        public async Task<DetainedLicenseDTO?>
            GetLastDetainedLicenseByLicenseIDAsync(int licenseID)
        {
            if (licenseID <= 0)
                return null;

            return await _dataAccess
                .GetLastDetainedLicenseByLicenseIDAsync(licenseID);
        }

        public async Task<bool> IsLicenseDetainedAsync(int licenseID)
        {
            if (licenseID <= 0)
                return false;

            return await _dataAccess.IsLicenseDetainedAsync(licenseID);
        }

        public async Task<SuccessMessageResponseIdDTO>
            DetainLicenseAsync(DetainLicenseDTO dto)
        {
            if (dto == null)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid detain data.", -1);
            }

            if (dto.LicenseId <= 0)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid License ID.", -1);
            }

            if (dto.CreatedByUserId <= 0)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid User ID.", -1);
            }

            if (dto.FineFees < 0 ||
                dto.FineFees > 214748.3647m ||
                decimal.Round(dto.FineFees, 4) != dto.FineFees)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid fine fees.", -1);
            }

            var result = await _dataAccess.DetainLicenseAsync(dto);

            return new SuccessMessageResponseIdDTO(
                result.Success,
                result.Message,
                result.ID);
        }

        public async Task<ReleaseDetainedLicensePreviewDTO?>
            GetReleasePreviewAsync(int detainID)
        {
            if (detainID <= 0)
                return null;

            return await _dataAccess.GetReleasePreviewAsync(
                detainID);
        }

        public async Task<ReleaseDetainedLicenseResultDTO>
            ReleaseDetainedLicenseAsync(ReleaseDetainedLicenseDTO dto)
        {
            if (dto == null)
            {
                return Failed("Invalid release data.");
            }

            if (dto.DetainId <= 0)
            {
                return Failed("Invalid Detain ID.");
            }

            if (dto.ReleasedByUserId <= 0)
            {
                return Failed("Invalid User ID.");
            }

            return await _dataAccess.ReleaseDetainedLicenseAsync(dto);
        }

        private ReleaseDetainedLicenseResultDTO Failed(string message)
        {
            return new ReleaseDetainedLicenseResultDTO(
                false,
                message,
                -1,
                -1,
                0,
                0);
        }
    }
}
