
namespace DVLDShared.DTOs.Drivers
{
    public class InternationalLicenseHistoryDTO
    {
        public InternationalLicenseHistoryDTO(
            int internationalLicenseId,
            int applicationId,
            int issuedUsingLocalLicenseId,
            DateTime issueDate,
            DateTime expirationDate,
            bool isActive)
        {
            InternationalLicenseId = internationalLicenseId;
            ApplicationId = applicationId;
            IssuedUsingLocalLicenseId = issuedUsingLocalLicenseId;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;
        }

        public int InternationalLicenseId { get; set; }
        public int ApplicationId { get; set; }
        public int IssuedUsingLocalLicenseId { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
