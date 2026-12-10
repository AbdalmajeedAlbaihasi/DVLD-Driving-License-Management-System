
namespace DVLDShared.DTOs.DetainedLicenses
{
    public class DetainedLicenseDTO
    {
        public int DetainId { get; set; }
        public int LicenseId { get; set; }
        public int DriverId { get; set; }
        public int PersonId { get; set; }
        public string NationalNo { get; set; } = "";
        public string FullName { get; set; } = "";
        public DateTime DetainDate { get; set; }
        public decimal FineFees { get; set; }
        public int CreatedByUserId { get; set; }
        public bool IsReleased { get; set; }
        public DateTime? ReleaseDate { get; set; }
        public int? ReleasedByUserId { get; set; }
        public int? ReleaseApplicationId { get; set; }
    }
}
