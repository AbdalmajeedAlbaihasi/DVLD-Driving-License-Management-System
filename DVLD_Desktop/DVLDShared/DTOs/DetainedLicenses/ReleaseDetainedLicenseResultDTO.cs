
namespace DVLDShared.DTOs.DetainedLicenses
{
    public class ReleaseDetainedLicenseResultDTO
    {
        public ReleaseDetainedLicenseResultDTO(
            bool success,
            string message,
            int detainId,
            int releaseApplicationId,
            decimal fineFees,
            decimal applicationFees)
        {
            Success = success;
            Message = message;
            DetainId = detainId;
            ReleaseApplicationId = releaseApplicationId;
            FineFees = fineFees;
            ApplicationFees = applicationFees;
            TotalFees = fineFees + applicationFees;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
        public int DetainId { get; set; }
        public int ReleaseApplicationId { get; set; }
        public decimal FineFees { get; set; }
        public decimal ApplicationFees { get; set; }
        public decimal TotalFees { get; set; }
    }
}
