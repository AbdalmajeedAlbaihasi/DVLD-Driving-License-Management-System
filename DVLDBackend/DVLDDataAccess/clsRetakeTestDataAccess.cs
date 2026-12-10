
using System.Data;
using DVLDDataAccess.Entities;
using DVLDShared.DTOs.Test_Appointment;
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess
{
    public class clsRetakeTestDataAccess
    {
        private readonly DVLDContext _context;

        public clsRetakeTestDataAccess(DVLDContext context)
        {
            _context = context;
        }

        public async Task<decimal?> GetRetakeTestFeesAsync()
        {
            return await _context.ApplicationTypes
                .AsNoTracking()
                .Where(a => a.ApplicationTypeId == 7)
                .Select(a => (decimal?)a.ApplicationFees)
                .FirstOrDefaultAsync();
        }

        public async Task<RetakeTestAppointmentDTO?>
            GetRetakeTestAppointmentByIDAsync(int testAppointmentID)
        {
            return await _context.TestAppointments
                .AsNoTracking()
                .Where(t =>
                    t.TestAppointmentId == testAppointmentID &&
                    t.RetakeTestApplicationId != null)
                .Select(t => new RetakeTestAppointmentDTO(
                    true,
                    "Retake test appointment found.",
                    t.TestAppointmentId,
                    t.RetakeTestApplicationId!.Value,
                    t.PaidFees,
                    t.RetakeTestApplication!.PaidFees
                ))
                .FirstOrDefaultAsync();
        }

        public async Task<RetakeTestAppointmentDTO?>
            AddNewRetakeTestAppointmentAsync(
                AddRetakeTestAppointmentDTO dto)
        {
            if (dto == null ||
                dto.TestTypeId < 1 ||
                dto.TestTypeId > 3 ||
                dto.LocalDrivingLicenseApplicationId <= 0 ||
                dto.CreatedByUserId <= 0 ||
                dto.AppointmentDate <= DateTime.Now)
                return null;

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var localApplication =
                    await _context.LocalDrivingLicenseApplications
                        .AsNoTracking()
                        .Where(a =>
                            a.LocalDrivingLicenseApplicationId ==
                            dto.LocalDrivingLicenseApplicationId)
                        .Select(a => new
                        {
                            a.Application.ApplicantPersonId,
                            a.Application.ApplicationStatus
                        })
                        .FirstOrDefaultAsync();

                if (localApplication == null ||
                    localApplication.ApplicationStatus != 1)
                    return null;

                bool isUserActive = await _context.Users
                    .AnyAsync(u =>
                        u.UserId == dto.CreatedByUserId &&
                        u.IsActive);

                if (!isUserActive)
                    return null;

                decimal? testFees = await _context.TestTypes
                    .Where(t => t.TestTypeId == dto.TestTypeId)
                    .Select(t => (decimal?)t.TestTypeFees)
                    .FirstOrDefaultAsync();

                decimal? retakeFees = await _context.ApplicationTypes
                    .Where(a => a.ApplicationTypeId == 7)
                    .Select(a => (decimal?)a.ApplicationFees)
                    .FirstOrDefaultAsync();

                if (testFees == null || retakeFees == null)
                    return null;

                bool hasActiveAppointment =
                    await _context.TestAppointments
                        .AnyAsync(t =>
                            t.LocalDrivingLicenseApplicationId ==
                            dto.LocalDrivingLicenseApplicationId &&
                            t.TestTypeId == dto.TestTypeId &&
                            !t.IsLocked);

                if (hasActiveAppointment)
                    return null;

                bool hasPassedTest = await _context.Tests
                    .AnyAsync(t =>
                        t.TestAppointment.LocalDrivingLicenseApplicationId ==
                        dto.LocalDrivingLicenseApplicationId &&
                        t.TestAppointment.TestTypeId == dto.TestTypeId &&
                        t.TestResult);

                if (hasPassedTest)
                    return null;

                if (dto.TestTypeId > 1)
                {
                    int requiredTestTypeID = dto.TestTypeId - 1;

                    bool hasPassedPreviousTest =
                        await _context.Tests
                            .AnyAsync(t =>
                                t.TestAppointment.LocalDrivingLicenseApplicationId ==
                                dto.LocalDrivingLicenseApplicationId &&
                                t.TestAppointment.TestTypeId ==
                                requiredTestTypeID &&
                                t.TestResult);

                    if (!hasPassedPreviousTest)
                        return null;
                }

                var lastAppointment =
                    await _context.TestAppointments
                        .Where(t =>
                            t.LocalDrivingLicenseApplicationId ==
                            dto.LocalDrivingLicenseApplicationId &&
                            t.TestTypeId == dto.TestTypeId)
                        .OrderByDescending(t => t.TestAppointmentId)
                        .Select(t => new
                        {
                            t.TestAppointmentId,
                            t.IsLocked
                        })
                        .FirstOrDefaultAsync();

                if (lastAppointment == null ||
                    !lastAppointment.IsLocked)
                    return null;

                bool? lastTestResult = await _context.Tests
                    .Where(t =>
                        t.TestAppointmentId ==
                        lastAppointment.TestAppointmentId)
                    .Select(t => (bool?)t.TestResult)
                    .FirstOrDefaultAsync();

                if (lastTestResult != false)
                    return null;

                DateTime currentDate = DateTime.Now;

                var retakeApplication = new Application
                {
                    ApplicantPersonId =
                        localApplication.ApplicantPersonId,
                    ApplicationDate = currentDate,
                    ApplicationTypeId = 7,
                    ApplicationStatus = 3,
                    LastStatusDate = currentDate,
                    PaidFees = retakeFees.Value,
                    CreatedByUserId = dto.CreatedByUserId
                };

                var testAppointment = new TestAppointment
                {
                    TestTypeId = dto.TestTypeId,
                    LocalDrivingLicenseApplicationId =
                        dto.LocalDrivingLicenseApplicationId,
                    AppointmentDate = dto.AppointmentDate,
                    PaidFees = testFees.Value,
                    CreatedByUserId = dto.CreatedByUserId,
                    IsLocked = false,
                    RetakeTestApplication = retakeApplication
                };

                await _context.TestAppointments
                    .AddAsync(testAppointment);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new RetakeTestAppointmentDTO(
                    true,
                    "Retake test appointment added successfully.",
                    testAppointment.TestAppointmentId,
                    retakeApplication.ApplicationId,
                    testFees.Value,
                    retakeFees.Value);
            }
            catch
            {
                return null;
            }
        }
    }
}
