
namespace DVLDShared.DTOs.Test_Appointment
{
    public class RetakeTestAppointmentDTO
    {
        public RetakeTestAppointmentDTO(
            bool success,
            string message,
            int testAppointmentId,
            int retakeTestApplicationId,
            decimal testFees,
            decimal retakeFees)
        {
            Success = success;
            Message = message;
            TestAppointmentId = testAppointmentId;
            RetakeTestApplicationId = retakeTestApplicationId;
            TestFees = testFees;
            RetakeFees = retakeFees;
            TotalFees = testFees + retakeFees;
        }

        public bool Success { get; set; }
        public string Message { get; set; }
        public int TestAppointmentId { get; set; }
        public int RetakeTestApplicationId { get; set; }
        public decimal TestFees { get; set; }
        public decimal RetakeFees { get; set; }
        public decimal TotalFees { get; set; }
    }
}
