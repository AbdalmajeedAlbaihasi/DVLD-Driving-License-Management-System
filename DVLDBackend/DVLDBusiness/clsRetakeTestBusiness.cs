
using DVLDDataAccess;
using DVLDShared.DTOs.Test_Appointment;

namespace DVLDBusiness
{
    public class clsRetakeTestBusiness
    {
        private readonly clsRetakeTestDataAccess _dataAccess;
        private readonly clsTestAppointmentDataAccess _appointmentDataAccess;
        private readonly clsTestDataAccess _testDataAccess;

        public clsRetakeTestBusiness(
            clsRetakeTestDataAccess dataAccess,
            clsTestAppointmentDataAccess appointmentDataAccess,
            clsTestDataAccess testDataAccess)
        {
            _dataAccess = dataAccess;
            _appointmentDataAccess = appointmentDataAccess;
            _testDataAccess = testDataAccess;
        }

        public async Task<RetakeTestAppointmentDTO?>
            GetRetakeTestAppointmentByIDAsync(int testAppointmentID)
        {
            if (testAppointmentID <= 0)
                return null;

            return await _dataAccess
                .GetRetakeTestAppointmentByIDAsync(testAppointmentID);
        }

        public async Task<RetakeTestAppointmentDTO>
            AddNewRetakeTestAppointmentAsync(
                AddRetakeTestAppointmentDTO dto)
        {
            if (dto == null)
                return Failed("Invalid appointment data.");

            if (dto.LocalDrivingLicenseApplicationId <= 0)
                return Failed("Invalid application ID.");

            if (dto.TestTypeId < 1 || dto.TestTypeId > 3)
                return Failed("Invalid test type ID.");

            if (dto.CreatedByUserId <= 0)
                return Failed("Invalid user ID.");

            if (dto.AppointmentDate <= DateTime.Now)
                return Failed("Appointment date must be in the future.");

            bool isApplicationActive =
                await _appointmentDataAccess
                    .IsLocalDrivingLicenseApplicationActiveAsync(
                        dto.LocalDrivingLicenseApplicationId);

            if (!isApplicationActive)
                return Failed("Local driving license application is not active.");

            bool isUserActive =
                await _appointmentDataAccess.IsUserActiveAsync(
                    dto.CreatedByUserId);

            if (!isUserActive)
                return Failed("User does not exist or is not active.");

            decimal? testFees =
                await _appointmentDataAccess.GetTestTypeFeesAsync(
                    dto.TestTypeId);

            decimal? retakeFees =
                await _dataAccess.GetRetakeTestFeesAsync();

            if (testFees == null || retakeFees == null)
                return Failed("Test fees or retake fees were not found.");

            bool hasActiveAppointment =
                await _appointmentDataAccess.HasActiveScheduledTestAsync(
                    dto.LocalDrivingLicenseApplicationId,
                    dto.TestTypeId);

            if (hasActiveAppointment)
                return Failed("An active test appointment already exists.");

            bool hasPassedTest =
                await _appointmentDataAccess.HasPassedTestTypeAsync(
                    dto.LocalDrivingLicenseApplicationId,
                    dto.TestTypeId);

            if (hasPassedTest)
                return Failed("Applicant has already passed this test.");

            if (dto.TestTypeId > 1)
            {
                bool hasPassedPreviousTest =
                    await _appointmentDataAccess.HasPassedTestTypeAsync(
                        dto.LocalDrivingLicenseApplicationId,
                        dto.TestTypeId - 1);

                if (!hasPassedPreviousTest)
                    return Failed("Previous test type must be passed first.");
            }

            bool hasTakenTest =
                await _appointmentDataAccess.HasTakenTestTypeAsync(
                    dto.LocalDrivingLicenseApplicationId,
                    dto.TestTypeId);

            if (!hasTakenTest)
                return Failed("Applicant has not taken this test before.");

            var lastAppointment =
                await _appointmentDataAccess.GetLastTestAppointmentAsync(
                    dto.LocalDrivingLicenseApplicationId,
                    dto.TestTypeId);

            if (lastAppointment == null || !lastAppointment.IsLocked)
                return Failed("Previous test appointment is not completed.");

            int testID = await _appointmentDataAccess.GetTestIDAsync(
                lastAppointment.TestAppointmentId);

            if (testID <= 0)
                return Failed("Previous test result was not found.");

            var lastTest = await _testDataAccess.GetTestInfoByIdAsync(
                testID);

            if (lastTest == null)
                return Failed("Previous test result was not found.");

            if (lastTest.TestResult)
                return Failed("Applicant has already passed this test.");

            RetakeTestAppointmentDTO? result =
                await _dataAccess.AddNewRetakeTestAppointmentAsync(dto);

            if (result == null)
                return Failed("Failed to create retake test appointment.");

            return result;
        }

        private RetakeTestAppointmentDTO Failed(string message)
        {
            return new RetakeTestAppointmentDTO(
                false, message, -1, -1, 0, 0);
        }
    }
}
