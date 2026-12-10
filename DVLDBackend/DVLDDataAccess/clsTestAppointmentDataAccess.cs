
using DVLDDataAccess.Entities;
using DVLDShared.DTOs.Test_Appointment;
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess
{
    public class clsTestAppointmentDataAccess
    {
        private readonly DVLDContext _context;

        public clsTestAppointmentDataAccess(DVLDContext context)
        {
            _context = context;
        }

        public async Task<TestAppointmentDTO?> GetTestAppointmentInfoByIDAsync(int testAppointmentID)
        {
            try
            {
                return await _context.TestAppointments
                    .AsNoTracking()
                    .Where(t => t.TestAppointmentId == testAppointmentID)
                    .Select(t => new TestAppointmentDTO(
                        t.TestAppointmentId,
                        t.TestTypeId,
                        t.LocalDrivingLicenseApplicationId,
                        t.AppointmentDate,
                        t.PaidFees,
                        t.CreatedByUserId,
                        t.IsLocked
                    ))
                    .FirstOrDefaultAsync();
            }
            catch
            {
                return null;
            }
        }

        public async Task<TestAppointmentDTO?> GetLastTestAppointmentAsync(
            int localDrivingLicenseApplicationID, int testTypeID)
        {
            try
            {
                return await _context.TestAppointments
                    .AsNoTracking()
                    .Where(t =>
                        t.LocalDrivingLicenseApplicationId == localDrivingLicenseApplicationID &&
                        t.TestTypeId == testTypeID)
                    .OrderByDescending(t => t.TestAppointmentId)
                    .Select(t => new TestAppointmentDTO(
                        t.TestAppointmentId,
                        t.TestTypeId,
                        t.LocalDrivingLicenseApplicationId,
                        t.AppointmentDate,
                        t.PaidFees,
                        t.CreatedByUserId,
                        t.IsLocked
                    ))
                    .FirstOrDefaultAsync();
            }
            catch
            {
                return null;
            }
        }

        public async Task<List<TestAppointmentViewDTO>> GetAllTestAppointmentsAsync()
        {
            try
            {
                return await _context.TestAppointmentsViews
                    .AsNoTracking()
                    .OrderByDescending(t => t.AppointmentDate)
                    .Select(t => new TestAppointmentViewDTO(
                        t.TestAppointmentId,
                        t.AppointmentDate,
                        t.PaidFees,
                        t.IsLocked
                    ))
                    .ToListAsync();
            }
            catch
            {
                return new List<TestAppointmentViewDTO>();
            }
        }

        public async Task<List<TestAppointmentListDTO>> GetApplicationTestAppointmentsPerTestTypeAsync(
            int localDrivingLicenseApplicationID, int testTypeID)
        {
            try
            {
                return await _context.TestAppointments
                    .AsNoTracking()
                    .Where(t =>
                        t.LocalDrivingLicenseApplicationId == localDrivingLicenseApplicationID &&
                        t.TestTypeId == testTypeID)
                    .OrderByDescending(t => t.TestAppointmentId)
                    .Select(t => new TestAppointmentListDTO(
                        t.TestAppointmentId,
                        t.AppointmentDate,
                        t.PaidFees,
                        t.IsLocked
                    ))
                    .ToListAsync();
            }
            catch
            {
                return new List<TestAppointmentListDTO>();
            }
        }

        public async Task<int> AddNewTestAppointmentAsync(AddNewTestAppointmentDTO dto)
        {
            try
            {
                var testAppointment = new TestAppointment
                {
                    TestTypeId = dto.TestTypeId,
                    LocalDrivingLicenseApplicationId = dto.LocalDrivingLicenseApplicationId,
                    AppointmentDate = dto.AppointmentDate,
                    PaidFees = dto.PaidFees,
                    CreatedByUserId = dto.CreatedByUserId,
                    IsLocked = false
                };

                await _context.TestAppointments.AddAsync(testAppointment);

                await _context.SaveChangesAsync();

                return testAppointment.TestAppointmentId;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<bool> UpdateTestAppointmentAsync(UpdateTestAppointmentDTO dto)
        {
            try
            {
                var testAppointment = await _context.TestAppointments
                    .FirstOrDefaultAsync(t =>
                        t.TestAppointmentId == dto.TestAppointmentId);

                if (testAppointment == null || testAppointment.IsLocked)
                    return false;

                testAppointment.AppointmentDate = dto.AppointmentDate;

                int rowsAffected = await _context.SaveChangesAsync();

                return rowsAffected > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<int> GetTestIDAsync(int testAppointmentID)
        {
            try
            {
                int? testID = await _context.Tests
                    .AsNoTracking()
                    .Where(t => t.TestAppointmentId == testAppointmentID)
                    .Select(t => (int?)t.TestId)
                    .FirstOrDefaultAsync();

                return testID ?? -1;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<bool> HasActiveScheduledTestAsync(
            int localDrivingLicenseApplicationID, int testTypeID)
        {
            return await _context.TestAppointments
                .AsNoTracking()
                .AnyAsync(t =>
                    t.LocalDrivingLicenseApplicationId == localDrivingLicenseApplicationID &&
                    t.TestTypeId == testTypeID &&
                    !t.IsLocked);
        }

        public async Task<bool> HasPassedTestTypeAsync(
            int localDrivingLicenseApplicationID, int testTypeID)
        {
            return await _context.Tests
                .AsNoTracking()
                .AnyAsync(t =>
                    t.TestAppointment.LocalDrivingLicenseApplicationId == localDrivingLicenseApplicationID &&
                    t.TestAppointment.TestTypeId == testTypeID &&
                    t.TestResult);
        }

        public async Task<bool> HasTakenTestTypeAsync(
            int localDrivingLicenseApplicationID, int testTypeID)
        {
            return await _context.Tests
                .AsNoTracking()
                .AnyAsync(t =>
                    t.TestAppointment.LocalDrivingLicenseApplicationId == localDrivingLicenseApplicationID &&
                    t.TestAppointment.TestTypeId == testTypeID);
        }

        public async Task<bool> IsLocalDrivingLicenseApplicationActiveAsync(
            int localDrivingLicenseApplicationID)
        {
            return await _context.LocalDrivingLicenseApplications
                .AsNoTracking()
                .AnyAsync(a =>
                    a.LocalDrivingLicenseApplicationId == localDrivingLicenseApplicationID &&
                    a.Application.ApplicationStatus == 1);
        }

        public async Task<bool> IsUserActiveAsync(int userID)
        {
            return await _context.Users
                .AsNoTracking()
                .AnyAsync(u => u.UserId == userID && u.IsActive);
        }

        public async Task<decimal?> GetTestTypeFeesAsync(int testTypeID)
        {
            return await _context.TestTypes
                .AsNoTracking()
                .Where(t => t.TestTypeId == testTypeID)
                .Select(t => (decimal?)t.TestTypeFees)
                .FirstOrDefaultAsync();
        }
    }
}
