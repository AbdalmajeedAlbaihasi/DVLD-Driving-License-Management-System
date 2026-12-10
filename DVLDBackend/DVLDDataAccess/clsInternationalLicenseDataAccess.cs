
using System.Data;
using DVLDDataAccess.Entities;
using DVLDShared.DTOs.InternationalLicenses;
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess
{
    public class clsInternationalLicenseDataAccess
    {
        private readonly DVLDContext _context;

        public clsInternationalLicenseDataAccess(DVLDContext context)
        {
            _context = context;
        }

        public async Task<InternationalLicenseDTO?>
            GetInternationalLicenseInfoByIDAsync(int internationalLicenseID)
        {
            return await _context.InternationalLicenses
                .AsNoTracking()
                .Where(l => l.InternationalLicenseId == internationalLicenseID)
                .Select(l => new InternationalLicenseDTO(
                    l.InternationalLicenseId,
                    l.ApplicationId,
                    l.DriverId,
                    l.IssuedUsingLocalLicenseId,
                    l.IssueDate,
                    l.ExpirationDate,
                    l.IsActive,
                    l.CreatedByUserId,
                    l.Application.PaidFees
                ))
                .FirstOrDefaultAsync();
        }

        public async Task<List<InternationalLicenseDTO>>
            GetAllInternationalLicensesAsync()
        {
            return await _context.InternationalLicenses
                .AsNoTracking()
                .OrderByDescending(l => l.InternationalLicenseId)
                .Select(l => new InternationalLicenseDTO(
                    l.InternationalLicenseId,
                    l.ApplicationId,
                    l.DriverId,
                    l.IssuedUsingLocalLicenseId,
                    l.IssueDate,
                    l.ExpirationDate,
                    l.IsActive,
                    l.CreatedByUserId,
                    l.Application.PaidFees
                ))
                .ToListAsync();
        }

        public async Task<int> GetActiveInternationalLicenseIDByDriverIDAsync(
            int driverID)
        {
            DateTime currentDate = DateTime.Now;

            int? licenseID = await _context.InternationalLicenses
                .AsNoTracking()
                .Where(l =>
                    l.DriverId == driverID &&
                    l.IsActive &&
                    l.IssueDate <= currentDate &&
                    l.ExpirationDate > currentDate)
                .OrderByDescending(l => l.ExpirationDate)
                .Select(l => (int?)l.InternationalLicenseId)
                .FirstOrDefaultAsync();

            return licenseID ?? -1;
        }

        public async Task<(bool Success, string Message, int ID)>
            IssueInternationalLicenseAsync(IssueInternationalLicenseDTO dto)
        {
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                DateTime currentDate = DateTime.Now;

                var localLicense = await _context.Licenses
                    .AsNoTracking()
                    .Where(l => l.LicenseId == dto.LocalLicenseId)
                    .Select(l => new
                    {
                        l.LicenseId,
                        l.DriverId,
                        l.Driver.PersonId,
                        l.LicenseClass,
                        l.IsActive,
                        l.IssueDate,
                        l.ExpirationDate
                    })
                    .FirstOrDefaultAsync();

                if (localLicense == null)
                    return (false, "Local license was not found.", -1);

                if (localLicense.LicenseClass != 3)
                    return (false, "Local license must be Class 3.", -1);

                if (!localLicense.IsActive ||
                    localLicense.IssueDate > currentDate ||
                    localLicense.ExpirationDate <= currentDate)
                    return (false, "Local license is not valid.", -1);

                bool isLicenseDetained =
                    await _context.DetainedLicenses
                        .AnyAsync(d =>
                            d.LicenseId == dto.LocalLicenseId &&
                            !d.IsReleased);

                if (isLicenseDetained)
                    return (false, "Local license is detained.", -1);

                bool isUserActive = await _context.Users
                    .AnyAsync(u =>
                        u.UserId == dto.CreatedByUserId &&
                        u.IsActive);

                if (!isUserActive)
                    return (false, "User does not exist or is not active.", -1);

                int activeInternationalLicenseID =
                    await GetActiveInternationalLicenseIDByDriverIDAsync(
                        localLicense.DriverId);

                if (activeInternationalLicenseID > 0)
                    return (false,
                        "Driver already has an active international license.",
                        -1);

                decimal? applicationFees =
                    await _context.ApplicationTypes
                        .Where(a => a.ApplicationTypeId == 6)
                        .Select(a => (decimal?)a.ApplicationFees)
                        .FirstOrDefaultAsync();

                if (applicationFees == null)
                    return (false, "International license fees were not found.", -1);

                var application = new Application
                {
                    ApplicantPersonId = localLicense.PersonId,
                    ApplicationDate = currentDate,
                    ApplicationTypeId = 6,
                    ApplicationStatus = 3,
                    LastStatusDate = currentDate,
                    PaidFees = applicationFees.Value,
                    CreatedByUserId = dto.CreatedByUserId
                };

                var internationalLicense = new InternationalLicense
                {
                    Application = application,
                    DriverId = localLicense.DriverId,
                    IssuedUsingLocalLicenseId = localLicense.LicenseId,
                    IssueDate = currentDate,
                    ExpirationDate = currentDate.AddYears(1),
                    IsActive = true,
                    CreatedByUserId = dto.CreatedByUserId
                };

                await _context.InternationalLicenses
                    .AddAsync(internationalLicense);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (
                    true,
                    "International license issued successfully.",
                    internationalLicense.InternationalLicenseId);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return (false, "Failed to issue international license.", -1);
            }
        }
    }
}
