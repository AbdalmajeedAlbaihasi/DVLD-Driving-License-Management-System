
namespace DVLDShared.DTOs.Test_Appointment
{
    public class AddRetakeTestAppointmentDTO
    {
        public AddRetakeTestAppointmentDTO(
            int testTypeId,
            int localDrivingLicenseApplicationId,
            DateTime appointmentDate,
            int createdByUserId)
        {
            TestTypeId = testTypeId;
            LocalDrivingLicenseApplicationId = localDrivingLicenseApplicationId;
            AppointmentDate = appointmentDate;
            CreatedByUserId = createdByUserId;
        }

        public int TestTypeId { get; set; }
        public int LocalDrivingLicenseApplicationId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public int CreatedByUserId { get; set; }
    }
}
