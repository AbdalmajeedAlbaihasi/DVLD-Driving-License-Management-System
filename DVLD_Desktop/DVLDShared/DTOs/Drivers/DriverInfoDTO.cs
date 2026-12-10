
namespace DVLDShared.DTOs.Drivers
{
    public class DriverInfoDTO
    {
        public DriverInfoDTO(
            int driverId,
            int personId,
            string nationalNo,
            string fullName,
            int createdByUserId,
            DateTime createdDate)
        {
            DriverId = driverId;
            PersonId = personId;
            NationalNo = nationalNo;
            FullName = fullName;
            CreatedByUserId = createdByUserId;
            CreatedDate = createdDate;
        }

        public int DriverId { get; set; }
        public int PersonId { get; set; }
        public string NationalNo { get; set; }
        public string FullName { get; set; }
        public int CreatedByUserId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}
