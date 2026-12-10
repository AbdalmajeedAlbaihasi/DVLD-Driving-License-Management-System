
namespace DVLDShared.DTOs.LicenseRenewal
{
    public class RenewDrivingLicenseResultDTO
    {
        public RenewDrivingLicenseResultDTO(
            bool success,
            string message,
            int oldLicenseId,
            int newLicenseId,
            int applicationId,
            decimal applicationFees,
            decimal licenseFees)
        {
            Success = success;
            Message = message;
            OldLicenseId = oldLicenseId;
            NewLicenseId = newLicenseId;
            ApplicationId = applicationId;
            ApplicationFees = applicationFees;
            LicenseFees = licenseFees;
            TotalFees = applicationFees + licenseFees;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
        public int OldLicenseId { get; set; }
        public int NewLicenseId { get; set; }
        public int ApplicationId { get; set; }
        public decimal ApplicationFees { get; set; }
        public decimal LicenseFees { get; set; }
        public decimal TotalFees { get; set; }
    }
}
