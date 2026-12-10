
using DVLDDataAccess;
using DVLDShared.DTOs;
using DVLDShared.DTOs.Test;
using DVLDShared.DTOs.Test_Appointment;

namespace DVLDBusiness
{
    public class clsTestBusiness
    {
        private readonly clsTestDataAccess _dataAccess;
        private readonly clsTestAppointmentDataAccess _appointmentDataAccess;

        public clsTestBusiness(
            clsTestDataAccess dataAccess,
            clsTestAppointmentDataAccess appointmentDataAccess)
        {
            _dataAccess = dataAccess;
            _appointmentDataAccess = appointmentDataAccess;
        }

        public async Task<TestDTO?> GetTestInfoByIdAsync(int testId)
        {
            if (testId <= 0)
                return null;

            return await _dataAccess.GetTestInfoByIdAsync(testId);
        }

        public async Task<TestDTO?> GetLastTestByPersonAndTestTypeAndLicenseClassAsync(
            int personId, int licenseClassId, int testTypeId)
        {
            if (personId <= 0 || licenseClassId <= 0 ||
                testTypeId < 1 || testTypeId > 3)
                return null;

            return await _dataAccess
                .GetLastTestByPersonAndTestTypeAndLicenseClassAsync(
                    personId, licenseClassId, testTypeId);
        }

        public async Task<List<TestDTO>> GetAllTestsAsync()
        {
            return await _dataAccess.GetAllTestsAsync();
        }

        public async Task<SuccessMessageResponseIdDTO> AddNewTestAsync(
            AddNewTestDTO testDTO)
        {
            if (testDTO == null)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid test data.", -1);

            if (testDTO.TestAppointmentId <= 0)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid Test Appointment ID.", -1);

            if (testDTO.CreatedByUserId <= 0)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid User ID.", -1);

            if (testDTO.Notes?.Length > 500)
                return new SuccessMessageResponseIdDTO(
                    false, "Test notes cannot exceed 500 characters.", -1);

            TestAppointmentDTO? appointment =
                await _appointmentDataAccess.GetTestAppointmentInfoByIDAsync(
                    testDTO.TestAppointmentId);

            if (appointment == null)
                return new SuccessMessageResponseIdDTO(
                    false, "Test appointment was not found.", -1);

            bool testExists =
                await _dataAccess.HasTestForAppointmentAsync(
                    testDTO.TestAppointmentId);

            if (testExists)
                return new SuccessMessageResponseIdDTO(
                    false, "Test result already exists for this appointment.", -1);

            if (appointment.IsLocked)
                return new SuccessMessageResponseIdDTO(
                    false, "Test appointment is already locked.", -1);


            bool isApplicationActive =
                await _appointmentDataAccess.IsLocalDrivingLicenseApplicationActiveAsync(
                    appointment.LocalDrivingLicenseApplicationId);

            if (!isApplicationActive)
                return new SuccessMessageResponseIdDTO(
                    false, "Local Driving License Application is not active.", -1);

            bool isUserActive =
                await _appointmentDataAccess.IsUserActiveAsync(
                    testDTO.CreatedByUserId);

            if (!isUserActive)
                return new SuccessMessageResponseIdDTO(
                    false, "User does not exist or is not active.", -1);

            int newTestId = await _dataAccess.AddNewTestAsync(testDTO);

            if (newTestId <= 0)
                return new SuccessMessageResponseIdDTO(
                    false, "Failed to save the test.", -1);

            return new SuccessMessageResponseIdDTO(
                true, "Test added successfully.", newTestId);
        }

        public async Task<SuccessMessageResponseIdDTO> UpdateTestAsync(
            UpdateTestDTO dto)
        {
            if (dto == null || dto.TestId <= 0 ||
                dto.TestAppointmentId <= 0 ||
                dto.CreatedByUserId <= 0)
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid test data.", -1);

            if (dto.Notes?.Length > 500)
                return new SuccessMessageResponseIdDTO(
                    false, "Test notes cannot exceed 500 characters.", -1);

            TestDTO? test = await _dataAccess.GetTestInfoByIdAsync(
                dto.TestId);

            if (test == null)
                return new SuccessMessageResponseIdDTO(
                    false, "Test was not found.", -1);

            if (test.TestAppointmentId != dto.TestAppointmentId ||
                test.TestResult != dto.TestResult ||
                test.CreatedByUserId != dto.CreatedByUserId)
                return new SuccessMessageResponseIdDTO(
                    false, "Only test notes can be updated.", -1);

            bool updated = await _dataAccess.UpdateTestAsync(dto);

            if (!updated)
                return new SuccessMessageResponseIdDTO(
                    false, "Failed to update the test.", -1);

            return new SuccessMessageResponseIdDTO(
                true, "Test updated successfully.", dto.TestId);
        }

        public async Task<byte> GetPassedTestCountAsync(
            int localDrivingLicenseApplicationId)
        {
            if (localDrivingLicenseApplicationId <= 0)
                return 0;

            return await _dataAccess.GetPassedTestCountAsync(
                localDrivingLicenseApplicationId);
        }

        public async Task<bool> PassedAllTestsAsync(
            int localDrivingLicenseApplicationId)
        {
            if (localDrivingLicenseApplicationId <= 0)
                return false;

            byte passedCount = await GetPassedTestCountAsync(
                localDrivingLicenseApplicationId);

            return passedCount == 3;
        }
    }
}
