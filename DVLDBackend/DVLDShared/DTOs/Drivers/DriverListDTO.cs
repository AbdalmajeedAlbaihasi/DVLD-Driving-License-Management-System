
namespace DVLDShared.DTOs.Drivers
{
    public class DriverListDTO
    {
        public DriverListDTO(
            int driverId,
            int personId,
            string nationalNo,
            string fullName,
            DateTime createdDate,
            int numberOfActiveLicenses)
        {
            DriverId = driverId;
            PersonId = personId;
            NationalNo = nationalNo;
            FullName = fullName;
            CreatedDate = createdDate;
            NumberOfActiveLicenses = numberOfActiveLicenses;
        }

        public int DriverId { get; set; }
        public int PersonId { get; set; }
        public string NationalNo { get; set; }
        public string FullName { get; set; }
        public DateTime CreatedDate { get; set; }
        public int NumberOfActiveLicenses { get; set; }
    }
}
