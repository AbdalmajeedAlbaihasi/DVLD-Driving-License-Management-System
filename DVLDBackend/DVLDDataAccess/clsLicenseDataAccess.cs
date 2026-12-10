
using System.Data;
using DVLDDataAccess.Entities;
using DVLDShared.DTOs.Licenses;
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess
{
    public class clsLicenseDataAccess
    {
        private readonly DVLDContext _context;

        public clsLicenseDataAccess(DVLDContext context)
        {
            _context = context;
        }

        public async Task<LicenseInfoDTO?> GetLicenseInfoByIDAsync(int licenseID)
        {
            try
            {
                return await _context.Licenses
                    .AsNoTracking()
                    .Where(l => l.LicenseId == licenseID)
                    .Select(l => new LicenseInfoDTO
                    {
                        LicenseId = l.LicenseId,
                        ApplicationId = l.ApplicationId,
                        DriverId = l.DriverId,
                        LicenseClass = l.LicenseClass,
                        IssueDate = l.IssueDate,
                        ExpirationDate = l.ExpirationDate,
                        Notes = l.Notes,
                        PaidFees = l.PaidFees,
                        IsActive = l.IsActive,
                        IssueReason = l.IssueReason,
                        CreatedByUserId = l.CreatedByUserId
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }

        public async Task<int> GetActiveLicenseIDByPersonIDAsync(
            int personID, int licenseClassID)
        {
            int? licenseID = await _context.Licenses
                .AsNoTracking()
                .Where(l =>
                    l.Driver.PersonId == personID &&
                    l.LicenseClass == licenseClassID &&
                    l.IsActive &&
                    l.ExpirationDate > DateTime.Now)
                .Select(l => (int?)l.LicenseId)
                .FirstOrDefaultAsync();

            return licenseID ?? -1;
        }

        public async Task<(bool Success, string Message, int ID)>
            IssueLicenseForTheFirstTimeAsync(IssueFirstTimeLicenseDTO dto)
        {
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var localApplication =
                    await _context.LocalDrivingLicenseApplications
                        .Include(a => a.Application)
                        .ThenInclude(a => a.ApplicantPerson)
                        .Include(a => a.LicenseClass)
                        .FirstOrDefaultAsync(a =>
                            a.LocalDrivingLicenseApplicationId ==
                            dto.LocalDrivingLicenseApplicationId);

                if (localApplication == null)
                    return (false, "Local driving license application was not found.", -1);

                if (localApplication.Application.ApplicationStatus != 1)
                    return (false, "Application is not active.", -1);

                if (localApplication.Application.ApplicationTypeId != 1)
                    return (false, "Invalid application type.", -1);

                bool isUserActive = await _context.Users
                    .AnyAsync(u =>
                        u.UserId == dto.CreatedByUserId &&
                        u.IsActive);

                if (!isUserActive)
                    return (false, "User does not exist or is not active.", -1);

                int personID =
                    localApplication.Application.ApplicantPersonId;

                int licenseClassID =
                    localApplication.LicenseClassId;

                byte minimumAge =
                    localApplication.LicenseClass.MinimumAllowedAge;

                DateTime dateOfBirth =
                    localApplication.Application.ApplicantPerson.DateOfBirth;

                if (dateOfBirth.Date >
                    DateTime.Today.AddYears(-minimumAge))
                    return (false, "Applicant does not meet the minimum age.", -1);

                bool licenseAlreadyIssued =
                    await _context.Licenses.AnyAsync(l =>
                        l.ApplicationId == localApplication.ApplicationId);

                if (licenseAlreadyIssued)
                    return (false, "A license has already been issued for this application.", -1);

                bool hasActiveLicense =
                    await _context.Licenses.AnyAsync(l =>
                        l.Driver.PersonId == personID &&
                        l.LicenseClass == licenseClassID &&
                        l.IsActive);

                if (hasActiveLicense)
                    return (false, "Applicant already has an active license for this class.", -1);

                List<int> passedTestTypes =
                    await _context.Tests
                        .AsNoTracking()
                        .Where(t =>
                            t.TestAppointment.LocalDrivingLicenseApplicationId ==
                            dto.LocalDrivingLicenseApplicationId &&
                            t.TestResult)
                        .Select(t => t.TestAppointment.TestTypeId)
                        .Distinct()
                        .ToListAsync();

                if (!passedTestTypes.Contains(1) ||
                    !passedTestTypes.Contains(2) ||
                    !passedTestTypes.Contains(3))
                    return (false, "Applicant has not passed all required tests.", -1);

                Driver? driver = await _context.Drivers
                    .FirstOrDefaultAsync(d => d.PersonId == personID);

                if (driver == null)
                {
                    driver = new Driver
                    {
                        PersonId = personID,
                        CreatedByUserId = dto.CreatedByUserId,
                        CreatedDate = DateTime.Now
                    };

                    await _context.Drivers.AddAsync(driver);
                }

                DateTime issueDate = DateTime.Now;

                var license = new License
                {
                    ApplicationId = localApplication.ApplicationId,
                    Driver = driver,
                    LicenseClass = licenseClassID,
                    IssueDate = issueDate,
                    ExpirationDate = issueDate.AddYears(
                        localApplication.LicenseClass.DefaultValidityLength),
                    Notes = string.IsNullOrWhiteSpace(dto.Notes)
                        ? null
                        : dto.Notes.Trim(),
                    PaidFees = localApplication.LicenseClass.ClassFees,
                    IsActive = true,
                    IssueReason = 1,
                    CreatedByUserId = dto.CreatedByUserId
                };

                await _context.Licenses.AddAsync(license);

                localApplication.Application.ApplicationStatus = 3;
                localApplication.Application.LastStatusDate = issueDate;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (true, "License issued successfully.", license.LicenseId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return (false, "Failed to issue license.", -1);
            }
        }


        public async Task<List<LicenseInfoDTO>> GetAllLicensesAsync()
        {
            try
            {
                return await _context.Licenses
                    .AsNoTracking()
                    .OrderByDescending(l => l.LicenseId)
                    .Select(l => new LicenseInfoDTO
                    {
                        LicenseId = l.LicenseId,
                        ApplicationId = l.ApplicationId,
                        DriverId = l.DriverId,
                        LicenseClass = l.LicenseClass,
                        IssueDate = l.IssueDate,
                        ExpirationDate = l.ExpirationDate,
                        Notes = l.Notes,
                        PaidFees = l.PaidFees,
                        IsActive = l.IsActive,
                        IssueReason = l.IssueReason,
                        CreatedByUserId = l.CreatedByUserId
                    })
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return new List<LicenseInfoDTO>();
            }
        }

        public async Task<LicenseInfoDTO?>
            GetLicenseInfoByApplicationIDAsync(int applicationID)
        {
            try
            {
                return await _context.Licenses
                    .AsNoTracking()
                    .Where(l => l.ApplicationId == applicationID)
                    .OrderByDescending(l => l.LicenseId)
                    .Select(l => new LicenseInfoDTO
                    {
                        LicenseId = l.LicenseId,
                        ApplicationId = l.ApplicationId,
                        DriverId = l.DriverId,
                        LicenseClass = l.LicenseClass,
                        IssueDate = l.IssueDate,
                        ExpirationDate = l.ExpirationDate,
                        Notes = l.Notes,
                        PaidFees = l.PaidFees,
                        IsActive = l.IsActive,
                        IssueReason = l.IssueReason,
                        CreatedByUserId = l.CreatedByUserId
                    })
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return null;
            }
        }

    }
}
