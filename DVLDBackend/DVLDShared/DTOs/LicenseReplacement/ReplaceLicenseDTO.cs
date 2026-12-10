
namespace DVLDShared.DTOs.LicenseReplacement
{
    public class ReplaceLicenseDTO
    {
        public int OldLicenseId { get; set; }
        public byte IssueReason { get; set; }
        public int CreatedByUserId { get; set; }
    }
}
