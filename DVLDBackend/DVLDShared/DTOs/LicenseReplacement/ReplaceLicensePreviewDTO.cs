
namespace DVLDShared.DTOs.LicenseReplacement
{
    public class ReplaceLicensePreviewDTO
    {
        public int OldLicenseId { get; set; }
        public int DriverId { get; set; }
        public int LicenseClassId { get; set; }
        public byte IssueReason { get; set; }
        public DateTime OldExpirationDate { get; set; }
        public DateTime NewExpirationDate { get; set; }
        public decimal ApplicationFees { get; set; }
        public decimal LicenseFees { get; set; }
        public decimal TotalFees { get; set; }
        public bool CanReplace { get; set; }
        public string Message { get; set; } = "";
    }
}
