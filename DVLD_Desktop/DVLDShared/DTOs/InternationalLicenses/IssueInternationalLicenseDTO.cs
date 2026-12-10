
namespace DVLDShared.DTOs.InternationalLicenses
{
    public class IssueInternationalLicenseDTO
    {
        public IssueInternationalLicenseDTO(
            int localLicenseId,
            int createdByUserId)
        {
            LocalLicenseId = localLicenseId;
            CreatedByUserId = createdByUserId;
        }

        public int LocalLicenseId { get; set; }
        public int CreatedByUserId { get; set; }
    }
}
