
namespace DVLDShared.DTOs.Licenses
{
    public class IssueFirstTimeLicenseDTO
    {
        public int LocalDrivingLicenseApplicationId { get; set; }
        public string? Notes { get; set; }
        public int CreatedByUserId { get; set; }
    }
}
