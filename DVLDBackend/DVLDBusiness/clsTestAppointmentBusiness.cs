
using DVLDDataAccess;
using DVLDShared.DTOs;
using DVLDShared.DTOs.Test_Appointment;

namespace DVLDBusiness
{
    public class clsTestAppointmentBusiness
    {
        private readonly clsTestAppointmentDataAccess _dataAccess;

        public clsTestAppointmentBusiness(
            clsTestAppointmentDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }

        public async Task<TestAppointmentDTO?> GetTestAppointmentInfoByIDAsync(
            int testAppointmentID)
        {
            if (testAppointmentID <= 0)
                return null;

            return await _dataAccess.GetTestAppointmentInfoByIDAsync(
                testAppointmentID);
        }

        public async Task<TestAppointmentDTO?> GetLastTestAppointmentAsync(
            int localDrivingLicenseApplicationID,
            int testTypeID)
        {
            if (localDrivingLicenseApplicationID <= 0 || testTypeID <= 0)
                return null;

            return await _dataAccess.GetLastTestAppointmentAsync(
                localDrivingLicenseApplicationID,
                testTypeID);
        }

        public async Task<List<TestAppointmentViewDTO>> GetAllTestAppointmentsAsync()
        {
            return await _dataAccess.GetAllTestAppointmentsAsync();
        }

        public async Task<List<TestAppointmentListDTO>>
            GetApplicationTestAppointmentsPerTestTypeAsync(
                int localDrivingLicenseApplicationID,
                int testTypeID)
        {
            if (localDrivingLicenseApplicationID <= 0 || testTypeID <= 0)
                return new List<TestAppointmentListDTO>();

            return await _dataAccess
                .GetApplicationTestAppointmentsPerTestTypeAsync(
                    localDrivingLicenseApplicationID,
                    testTypeID);
        }

        public async Task<SuccessMessageResponseIdDTO>
            AddNewTestAppointmentAsync(AddNewTestAppointmentDTO dto)
        {
            if (dto == null)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Appointment data cannot be null.", -1);
            }

            if (dto.LocalDrivingLicenseApplicationId <= 0)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid Local Driving License Application ID.", -1);
            }

            if (dto.TestTypeId < 1 || dto.TestTypeId > 3)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid Test Type ID.", -1);
            }

            if (dto.CreatedByUserId <= 0)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid User ID.", -1);
            }

            if (dto.AppointmentDate.Date < DateTime.Today)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Appointment date cannot be in the past.", -1);
            }

            bool isApplicationActive =
                await _dataAccess.IsLocalDrivingLicenseApplicationActiveAsync(
                    dto.LocalDrivingLicenseApplicationId);

            if (!isApplicationActive)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Local Driving License Application is not active.", -1);
            }

            bool isUserActive =
                await _dataAccess.IsUserActiveAsync(dto.CreatedByUserId);

            if (!isUserActive)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "User does not exist or is not active.", -1);
            }

            decimal? testFees =
                await _dataAccess.GetTestTypeFeesAsync(dto.TestTypeId);

            if (testFees == null)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Test type was not found.", -1);
            }

            if (dto.PaidFees != testFees.Value)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid test fees.", -1);
            }

            bool hasActiveAppointment =
                await _dataAccess.HasActiveScheduledTestAsync(
                    dto.LocalDrivingLicenseApplicationId,
                    dto.TestTypeId);

            if (hasActiveAppointment)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "An active appointment already exists for this test.", -1);
            }

            bool hasPassedTest =
                await _dataAccess.HasPassedTestTypeAsync(
                    dto.LocalDrivingLicenseApplicationId,
                    dto.TestTypeId);

            if (hasPassedTest)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Applicant has already passed this test.", -1);
            }

            if (dto.TestTypeId == 2)
            {
                bool hasPassedVisionTest =
                    await _dataAccess.HasPassedTestTypeAsync(
                        dto.LocalDrivingLicenseApplicationId, 1);

                if (!hasPassedVisionTest)
                {
                    return new SuccessMessageResponseIdDTO(
                        false, "Vision test must be passed first.", -1);
                }
            }

            if (dto.TestTypeId == 3)
            {
                bool hasPassedWrittenTest =
                    await _dataAccess.HasPassedTestTypeAsync(
                        dto.LocalDrivingLicenseApplicationId, 2);

                if (!hasPassedWrittenTest)
                {
                    return new SuccessMessageResponseIdDTO(
                        false, "Written test must be passed first.", -1);
                }
            }

            var lastAppointment =
                await _dataAccess.GetLastTestAppointmentAsync(
                    dto.LocalDrivingLicenseApplicationId,
                    dto.TestTypeId);

            if (lastAppointment != null && lastAppointment.IsLocked)
            {
                int testID =
                    await _dataAccess.GetTestIDAsync(
                        lastAppointment.TestAppointmentId);

                if (testID <= 0)
                {
                    return new SuccessMessageResponseIdDTO(
                        false, "Previous test result was not found.", -1);
                }
            }

            bool hasTakenTest =
                await _dataAccess.HasTakenTestTypeAsync(
                    dto.LocalDrivingLicenseApplicationId,
                    dto.TestTypeId);

            if (hasTakenTest)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Retake test application and fees are required.", -1);
            }

            int newID =
                await _dataAccess.AddNewTestAppointmentAsync(dto);

            if (newID <= 0)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Failed to add test appointment.", -1);
            }

            return new SuccessMessageResponseIdDTO(
                true, "Test appointment added successfully.", newID);
        }

        public async Task<SuccessMessageResponseIdDTO>
            UpdateTestAppointmentAsync(UpdateTestAppointmentDTO dto)
        {
            if (dto == null || dto.TestAppointmentId <= 0)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Invalid appointment data.", -1);
            }

            var appointment =
                await _dataAccess.GetTestAppointmentInfoByIDAsync(
                    dto.TestAppointmentId);

            if (appointment == null)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Test appointment was not found.", -1);
            }

            if (appointment.IsLocked)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Cannot update a locked appointment.", -1);
            }

            if (dto.AppointmentDate.Date < DateTime.Today)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Appointment date cannot be in the past.", -1);
            }

            bool isApplicationActive =
                await _dataAccess.IsLocalDrivingLicenseApplicationActiveAsync(
                    appointment.LocalDrivingLicenseApplicationId);

            if (!isApplicationActive)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Local Driving License Application is not active.", -1);
            }

            if (appointment.AppointmentDate == dto.AppointmentDate)
            {
                return new SuccessMessageResponseIdDTO(
                    true, "Appointment date is already up to date.",
                    dto.TestAppointmentId);
            }

            bool updated =
                await _dataAccess.UpdateTestAppointmentAsync(dto);

            if (!updated)
            {
                return new SuccessMessageResponseIdDTO(
                    false, "Failed to update test appointment.", -1);
            }

            return new SuccessMessageResponseIdDTO(
                true, "Test appointment updated successfully.",
                dto.TestAppointmentId);
        }

        public async Task<int> GetTestIDAsync(int testAppointmentID)
        {
            if (testAppointmentID <= 0)
                return -1;

            return await _dataAccess.GetTestIDAsync(testAppointmentID);
        }
    }
}
