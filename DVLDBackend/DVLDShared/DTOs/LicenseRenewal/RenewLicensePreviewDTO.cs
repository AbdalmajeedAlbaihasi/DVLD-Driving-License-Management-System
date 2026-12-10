
namespace DVLDShared.DTOs.LicenseRenewal
{
    public class RenewLicensePreviewDTO
    {
        public int OldLicenseId { get; set; }
        public int DriverId { get; set; }
        public int LicenseClassId { get; set; }
        public DateTime OldExpirationDate { get; set; }
        public DateTime NewIssueDate { get; set; }
        public DateTime NewExpirationDate { get; set; }
        public decimal ApplicationFees { get; set; }
        public decimal LicenseFees { get; set; }
        public decimal TotalFees { get; set; }
        public bool CanRenew { get; set; }
        public string Message { get; set; } = "";
    }
}
