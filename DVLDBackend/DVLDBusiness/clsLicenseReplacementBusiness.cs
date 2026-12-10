
using DVLDDataAccess;
using DVLDShared.DTOs.LicenseReplacement;

namespace DVLDBusiness
{
    public class clsLicenseReplacementBusiness
    {
        private readonly clsLicenseReplacementDataAccess _dataAccess;

        public clsLicenseReplacementBusiness(
            clsLicenseReplacementDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<ReplaceLicensePreviewDTO?>
            GetReplaceLicensePreviewAsync(
                int oldLicenseID, byte issueReason)
        {
            if (oldLicenseID <= 0)
                return null;

            if (issueReason != 3 && issueReason != 4)
                return null;

            return await _dataAccess.GetReplaceLicensePreviewAsync(
                oldLicenseID, issueReason);
        }

        public async Task<ReplaceLicenseResultDTO>
            ReplaceLicenseAsync(ReplaceLicenseDTO dto)
        {
            if (dto == null)
                return Failed("Invalid replacement data.");

            if (dto.OldLicenseId <= 0)
                return Failed("Invalid Old License ID.");

            if (dto.CreatedByUserId <= 0)
                return Failed("Invalid User ID.");

            if (dto.IssueReason != 3 && dto.IssueReason != 4)
                return Failed("Invalid Issue Reason.");

            return await _dataAccess.ReplaceLicenseAsync(dto);
        }

        private ReplaceLicenseResultDTO Failed(string message)
        {
            return new ReplaceLicenseResultDTO(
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
