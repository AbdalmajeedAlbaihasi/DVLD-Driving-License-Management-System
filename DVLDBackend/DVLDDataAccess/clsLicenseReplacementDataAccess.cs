
using System.Data;
using DVLDDataAccess.Entities;
using DVLDShared.DTOs.LicenseReplacement;
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess
{
    public class clsLicenseReplacementDataAccess
    {
        private readonly DVLDContext _context;

        public clsLicenseReplacementDataAccess(DVLDContext context)
        {
            _context = context;
        }

        public async Task<ReplaceLicensePreviewDTO?>
            GetReplaceLicensePreviewAsync(int oldLicenseID, byte issueReason)
        {
            if (issueReason != 3 && issueReason != 4)
                return null;

            var oldLicense = await _context.Licenses
                .AsNoTracking()
                .Where(l => l.LicenseId == oldLicenseID)
                .Select(l => new
                {
                    l.LicenseId,
                    l.DriverId,
                    l.LicenseClass,
                    l.IssueDate,
                    l.ExpirationDate,
                    l.IsActive
                })
                .FirstOrDefaultAsync();

            if (oldLicense == null)
                return null;

            int applicationTypeID = issueReason == 3 ? 4 : 3;

            decimal? applicationFees = await _context.ApplicationTypes
                .AsNoTracking()
                .Where(a => a.ApplicationTypeId == applicationTypeID)
                .Select(a => (decimal?)a.ApplicationFees)
                .FirstOrDefaultAsync();

            bool isDetained = await _context.DetainedLicenses
                .AsNoTracking()
                .AnyAsync(d =>
                    d.LicenseId == oldLicenseID &&
                    !d.IsReleased);

            bool hasAnotherActiveLicense = await _context.Licenses
                .AsNoTracking()
                .AnyAsync(l =>
                    l.DriverId == oldLicense.DriverId &&
                    l.LicenseClass == oldLicense.LicenseClass &&
                    l.LicenseId != oldLicenseID &&
                    l.IsActive);

            bool canReplace = true;
            string message = "License can be replaced.";

            if (!oldLicense.IsActive)
            {
                canReplace = false;
                message = "License is not active.";
            }
            else if (oldLicense.IssueDate > DateTime.Now)
            {
                canReplace = false;
                message = "License issue date is invalid.";
            }
            else if (isDetained)
            {
                canReplace = false;
                message = "License is detained.";
            }
            else if (hasAnotherActiveLicense)
            {
                canReplace = false;
                message = "Driver already has another active license for this class.";
            }
            else if (applicationFees == null)
            {
                canReplace = false;
                message = "Replacement application fees were not found.";
            }

            decimal fees = applicationFees ?? 0;

            return new ReplaceLicensePreviewDTO
            {
                OldLicenseId = oldLicense.LicenseId,
                DriverId = oldLicense.DriverId,
                LicenseClassId = oldLicense.LicenseClass,
                IssueReason = issueReason,
                OldExpirationDate = oldLicense.ExpirationDate,
                NewExpirationDate = oldLicense.ExpirationDate,
                ApplicationFees = fees,
                LicenseFees = 0,
                TotalFees = fees,
                CanReplace = canReplace,
                Message = message
            };
        }

        public async Task<ReplaceLicenseResultDTO>
            ReplaceLicenseAsync(ReplaceLicenseDTO dto)
        {
            if (dto == null || dto.OldLicenseId <= 0 ||
                dto.CreatedByUserId <= 0 ||
                (dto.IssueReason != 3 && dto.IssueReason != 4))
                return Failed("Invalid replacement data.",
                    dto?.OldLicenseId ?? -1);

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                DateTime currentDate = DateTime.Now;

                var oldLicense = await _context.Licenses
                    .Include(l => l.Driver)
                    .FirstOrDefaultAsync(l =>
                        l.LicenseId == dto.OldLicenseId);

                if (oldLicense == null)
                    return Failed("License was not found.",
                        dto.OldLicenseId);

                if (!oldLicense.IsActive)
                    return Failed("License is not active.",
                        dto.OldLicenseId);

                if (oldLicense.IssueDate > currentDate)
                    return Failed("License issue date is invalid.",
                        dto.OldLicenseId);

                bool isDetained = await _context.DetainedLicenses
                    .AnyAsync(d =>
                        d.LicenseId == dto.OldLicenseId &&
                        !d.IsReleased);

                if (isDetained)
                    return Failed("License is detained.",
                        dto.OldLicenseId);

                bool hasAnotherActiveLicense = await _context.Licenses
                    .AnyAsync(l =>
                        l.DriverId == oldLicense.DriverId &&
                        l.LicenseClass == oldLicense.LicenseClass &&
                        l.LicenseId != oldLicense.LicenseId &&
                        l.IsActive);

                if (hasAnotherActiveLicense)
                    return Failed(
                        "Driver already has another active license for this class.",
                        dto.OldLicenseId);

                bool isUserActive = await _context.Users
                    .AnyAsync(u =>
                        u.UserId == dto.CreatedByUserId &&
                        u.IsActive);

                if (!isUserActive)
                    return Failed(
                        "User does not exist or is not active.",
                        dto.OldLicenseId);

                int applicationTypeID =
                    dto.IssueReason == 3 ? 4 : 3;

                decimal? applicationFees = await _context.ApplicationTypes
                    .Where(a => a.ApplicationTypeId == applicationTypeID)
                    .Select(a => (decimal?)a.ApplicationFees)
                    .FirstOrDefaultAsync();

                if (applicationFees == null)
                    return Failed(
                        "Replacement application fees were not found.",
                        dto.OldLicenseId);

                var application = new Application
                {
                    ApplicantPersonId = oldLicense.Driver.PersonId,
                    ApplicationDate = currentDate,
                    ApplicationTypeId = applicationTypeID,
                    ApplicationStatus = 3,
                    LastStatusDate = currentDate,
                    PaidFees = applicationFees.Value,
                    CreatedByUserId = dto.CreatedByUserId
                };

                var newLicense = new License
                {
                    Application = application,
                    DriverId = oldLicense.DriverId,
                    LicenseClass = oldLicense.LicenseClass,
                    IssueDate = currentDate,
                    ExpirationDate = oldLicense.ExpirationDate,
                    Notes = oldLicense.Notes,
                    PaidFees = 0,
                    IsActive = true,
                    IssueReason = dto.IssueReason,
                    CreatedByUserId = dto.CreatedByUserId
                };

                await _context.Applications.AddAsync(application);
                await _context.Licenses.AddAsync(newLicense);

                oldLicense.IsActive = false;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ReplaceLicenseResultDTO(
                    true,
                    "License replaced successfully.",
                    oldLicense.LicenseId,
                    newLicense.LicenseId,
                    application.ApplicationId,
                    applicationFees.Value,
                    newLicense.PaidFees);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return Failed(
                    "Failed to replace driving license.",
                    dto.OldLicenseId);
            }
        }

        private ReplaceLicenseResultDTO Failed(
            string message, int oldLicenseID)
        {
            return new ReplaceLicenseResultDTO(
                false,
                message,
                oldLicenseID,
                -1,
                -1,
                0,
                0);
        }
    }
}
