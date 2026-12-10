
using System.Data;
using DVLDDataAccess.Entities;
using DVLDShared.DTOs.Test;
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess
{
    public class clsTestDataAccess
    {
        private readonly DVLDContext _context;

        public clsTestDataAccess(DVLDContext context)
        {
            _context = context;
        }

        public async Task<TestDTO?> GetTestInfoByIdAsync(int testId)
        {
            return await _context.Tests
                .AsNoTracking()
                .Where(t => t.TestId == testId)
                .Select(t => new TestDTO(
                    t.TestId,
                    t.TestAppointmentId,
                    t.TestResult,
                    t.Notes ?? "",
                    t.CreatedByUserId
                ))
                .FirstOrDefaultAsync();
        }

        public async Task<TestDTO?> GetLastTestByPersonAndTestTypeAndLicenseClassAsync(
            int personId, int licenseClassId, int testTypeId)
        {
            return await _context.Tests
                .AsNoTracking()
                .Where(t =>
                    t.TestAppointment.LocalDrivingLicenseApplication.Application.ApplicantPersonId == personId &&
                    t.TestAppointment.LocalDrivingLicenseApplication.LicenseClassId == licenseClassId &&
                    t.TestAppointment.TestTypeId == testTypeId)
                .OrderByDescending(t => t.TestAppointmentId)
                .ThenByDescending(t => t.TestId)
                .Select(t => new TestDTO(
                    t.TestId,
                    t.TestAppointmentId,
                    t.TestResult,
                    t.Notes ?? "",
                    t.CreatedByUserId
                ))
                .FirstOrDefaultAsync();
        }

        public async Task<List<TestDTO>> GetAllTestsAsync()
        {
            return await _context.Tests
                .AsNoTracking()
                .OrderBy(t => t.TestId)
                .Select(t => new TestDTO(
                    t.TestId,
                    t.TestAppointmentId,
                    t.TestResult,
                    t.Notes ?? "",
                    t.CreatedByUserId
                ))
                .ToListAsync();
        }

        public async Task<bool> HasTestForAppointmentAsync(int testAppointmentId)
        {
            return await _context.Tests
                .AsNoTracking()
                .AnyAsync(t =>
                    t.TestAppointmentId == testAppointmentId);
        }

        public async Task<int> AddNewTestAsync(AddNewTestDTO dto)
        {
            if (dto == null ||
                dto.TestAppointmentId <= 0 ||
                dto.CreatedByUserId <= 0 ||
                dto.Notes?.Length > 500)
                return -1;

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var appointment = await _context.TestAppointments
                    .Include(t => t.LocalDrivingLicenseApplication)
                    .ThenInclude(t => t.Application)
                    .FirstOrDefaultAsync(t =>
                        t.TestAppointmentId == dto.TestAppointmentId);

                if (appointment == null || appointment.IsLocked)
                    return -1;


                if (appointment.LocalDrivingLicenseApplication
                    .Application.ApplicationStatus != 1)
                    return -1;

                bool testExists = await _context.Tests
                    .AnyAsync(t =>
                        t.TestAppointmentId == dto.TestAppointmentId);

                if (testExists)
                    return -1;

                bool isUserActive = await _context.Users
                    .AnyAsync(u =>
                        u.UserId == dto.CreatedByUserId &&
                        u.IsActive);

                if (!isUserActive)
                    return -1;

                var test = new Test
                {
                    TestAppointmentId = dto.TestAppointmentId,
                    TestResult = dto.TestResult,
                    Notes = string.IsNullOrWhiteSpace(dto.Notes)
                        ? null
                        : dto.Notes.Trim(),
                    CreatedByUserId = dto.CreatedByUserId
                };

                await _context.Tests.AddAsync(test);

                appointment.IsLocked = true;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return test.TestId;
            }
            catch
            {
                return -1;
            }
        }

        public async Task<bool> UpdateTestAsync(UpdateTestDTO dto)
        {
            if (dto == null || dto.TestId <= 0)
                return false;

            try
            {
                var test = await _context.Tests
                    .FirstOrDefaultAsync(t => t.TestId == dto.TestId);

                if (test == null)
                    return false;

                if (test.TestAppointmentId != dto.TestAppointmentId ||
                    test.CreatedByUserId != dto.CreatedByUserId ||
                    test.TestResult != dto.TestResult)
                    return false;

                string? notes = string.IsNullOrWhiteSpace(dto.Notes)
                    ? null
                    : dto.Notes.Trim();

                if (notes?.Length > 500)
                    return false;

                if (test.Notes == notes)
                    return true;

                test.Notes = notes;

                int rowsAffected = await _context.SaveChangesAsync();

                return rowsAffected > 0;
            }
            catch
            {
                return false;
            }
        }

        public async Task<byte> GetPassedTestCountAsync(
            int localDrivingLicenseApplicationId)
        {
            int count = await _context.Tests
                .AsNoTracking()
                .Where(t =>
                    t.TestAppointment.LocalDrivingLicenseApplicationId ==
                    localDrivingLicenseApplicationId &&
                    t.TestResult)
                .Select(t => t.TestAppointment.TestTypeId)
                .Distinct()
                .CountAsync();

            return (byte)count;
        }
    }
}
