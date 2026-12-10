
namespace DVLDShared.DTOs.Drivers
{
    public class LocalLicenseHistoryDTO
    {
        public LocalLicenseHistoryDTO(
            int licenseId,
            int applicationId,
            string className,
            DateTime issueDate,
            DateTime expirationDate,
            bool isActive)
        {
            LicenseId = licenseId;
            ApplicationId = applicationId;
            ClassName = className;
            IssueDate = issueDate;
            ExpirationDate = expirationDate;
            IsActive = isActive;
        }

        public int LicenseId { get; set; }
        public int ApplicationId { get; set; }
        public string ClassName { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public bool IsActive { get; set; }
    }
}
