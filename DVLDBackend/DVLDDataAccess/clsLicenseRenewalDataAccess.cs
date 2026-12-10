
using System.Data;
using DVLDDataAccess.Entities;
using DVLDShared.DTOs.LicenseRenewal;
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess
{
    public class clsLicenseRenewalDataAccess
    {
        private readonly DVLDContext _context;

        public clsLicenseRenewalDataAccess(DVLDContext context)
        {
            _context = context;
        }

        public async Task<RenewLicensePreviewDTO?>
            GetRenewLicensePreviewAsync(int oldLicenseID)
        {
            DateTime currentDate = DateTime.Now;

            var oldLicense = await _context.Licenses
                .AsNoTracking()
                .Where(l => l.LicenseId == oldLicenseID)
                .Select(l => new
                {
                    l.LicenseId,
                    l.DriverId,
                    l.LicenseClass,
                    l.ExpirationDate,
                    l.IsActive,
                    l.LicenseClassNavigation.DefaultValidityLength,
                    l.LicenseClassNavigation.ClassFees
                })
                .FirstOrDefaultAsync();

            if (oldLicense == null)
                return null;

            decimal? applicationFees = await _context.ApplicationTypes
                .AsNoTracking()
                .Where(a => a.ApplicationTypeId == 2)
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

            bool canRenew = true;
            string message = "License can be renewed.";

            if (!oldLicense.IsActive)
            {
                canRenew = false;
                message = "License is not active.";
            }
            else if (oldLicense.ExpirationDate > currentDate)
            {
                canRenew = false;
                message = "License has not expired yet.";
            }
            else if (isDetained)
            {
                canRenew = false;
                message = "License is detained.";
            }
            else if (hasAnotherActiveLicense)
            {
                canRenew = false;
                message = "Driver already has another active license for this class.";
            }
            else if (applicationFees == null)
            {
                canRenew = false;
                message = "Renewal application fees were not found.";
            }
            else if (oldLicense.DefaultValidityLength == 0)
            {
                canRenew = false;
                message = "Invalid license validity length.";
            }

            decimal renewalFees = applicationFees ?? 0;

            return new RenewLicensePreviewDTO
            {
                OldLicenseId = oldLicense.LicenseId,
                DriverId = oldLicense.DriverId,
                LicenseClassId = oldLicense.LicenseClass,
                OldExpirationDate = oldLicense.ExpirationDate,
                NewIssueDate = currentDate,
                NewExpirationDate = currentDate.AddYears(
                    oldLicense.DefaultValidityLength),
                ApplicationFees = renewalFees,
                LicenseFees = oldLicense.ClassFees,
                TotalFees = renewalFees + oldLicense.ClassFees,
                CanRenew = canRenew,
                Message = message
            };
        }

        public async Task<RenewDrivingLicenseResultDTO>
            RenewDrivingLicenseAsync(RenewDrivingLicenseDTO dto)
        {
            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                DateTime currentDate = DateTime.Now;

                var oldLicense = await _context.Licenses
                    .Include(l => l.Driver)
                    .Include(l => l.LicenseClassNavigation)
                    .FirstOrDefaultAsync(l =>
                        l.LicenseId == dto.OldLicenseId);

                if (oldLicense == null)
                    return Failed("License was not found.", dto.OldLicenseId);

                if (!oldLicense.IsActive)
                    return Failed("License is not active.", dto.OldLicenseId);

                if (oldLicense.ExpirationDate > currentDate)
                    return Failed("License has not expired yet.", dto.OldLicenseId);

                bool isDetained = await _context.DetainedLicenses
                    .AnyAsync(d =>
                        d.LicenseId == dto.OldLicenseId &&
                        !d.IsReleased);

                if (isDetained)
                    return Failed("License is detained.", dto.OldLicenseId);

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

                decimal? applicationFees = await _context.ApplicationTypes
                    .Where(a => a.ApplicationTypeId == 2)
                    .Select(a => (decimal?)a.ApplicationFees)
                    .FirstOrDefaultAsync();

                if (applicationFees == null)
                    return Failed(
                        "Renewal application fees were not found.",
                        dto.OldLicenseId);

                if (oldLicense.LicenseClassNavigation.DefaultValidityLength == 0)
                    return Failed(
                        "Invalid license validity length.",
                        dto.OldLicenseId);

                var application = new Application
                {
                    ApplicantPersonId = oldLicense.Driver.PersonId,
                    ApplicationDate = currentDate,
                    ApplicationTypeId = 2,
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
                    ExpirationDate = currentDate.AddYears(
                        oldLicense.LicenseClassNavigation.DefaultValidityLength),
                    Notes = string.IsNullOrWhiteSpace(dto.Notes)
                        ? null
                        : dto.Notes.Trim(),
                    PaidFees = oldLicense.LicenseClassNavigation.ClassFees,
                    IsActive = true,
                    IssueReason = 2,
                    CreatedByUserId = dto.CreatedByUserId
                };

                await _context.Applications.AddAsync(application);
                await _context.Licenses.AddAsync(newLicense);

                oldLicense.IsActive = false;

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new RenewDrivingLicenseResultDTO(
                    true,
                    "Driving license renewed successfully.",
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
                    "Failed to renew driving license.",
                    dto.OldLicenseId);
            }
        }

        private RenewDrivingLicenseResultDTO Failed(
            string message, int oldLicenseID)
        {
            return new RenewDrivingLicenseResultDTO(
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
