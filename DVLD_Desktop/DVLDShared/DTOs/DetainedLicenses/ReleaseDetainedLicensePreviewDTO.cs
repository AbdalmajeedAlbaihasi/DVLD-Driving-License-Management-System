
namespace DVLDShared.DTOs.DetainedLicenses
{
    public class ReleaseDetainedLicensePreviewDTO
    {
        public int DetainId { get; set; }
        public int LicenseId { get; set; }
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public decimal ApplicationFees { get; set; }
        public decimal TotalFees { get; set; }
        public bool CanRelease { get; set; }
        public string Message { get; set; } = "";
    }
}
