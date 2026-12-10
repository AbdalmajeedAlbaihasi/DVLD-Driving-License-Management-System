
namespace DVLDShared.DTOs.LicenseRenewal
{
    public class RenewDrivingLicenseDTO
    {
        public int OldLicenseId { get; set; }
        public string? Notes { get; set; }
        public int CreatedByUserId { get; set; }
    }
}
