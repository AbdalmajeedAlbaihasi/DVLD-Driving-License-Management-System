
using System.Data;
using DVLDDataAccess.Entities;
using DVLDShared.DTOs.DetainedLicenses;
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess
{
    public class clsDetainedLicenseDataAccess
    {
        private readonly DVLDContext _context;

        public clsDetainedLicenseDataAccess(DVLDContext context)
        {
            _context = context;
        }

        private IQueryable<DetainedLicenseDTO> GetDetainedLicensesQuery()
        {
            return _context.DetainedLicenses
                .AsNoTracking()
                .Select(d => new DetainedLicenseDTO
                {
                    DetainId = d.DetainId,
                    LicenseId = d.LicenseId,
                    DriverId = d.License.DriverId,
                    PersonId = d.License.Driver.PersonId,
                    NationalNo = d.License.Driver.Person.NationalNo,
                    FullName = (
                        d.License.Driver.Person.FirstName + " " +
                        d.License.Driver.Person.SecondName + " " +
                        (d.License.Driver.Person.ThirdName ?? "") + " " +
                        d.License.Driver.Person.LastName
                    ).Trim(),
                    DetainDate = d.DetainDate,
                    FineFees = d.FineFees,
                    CreatedByUserId = d.CreatedByUserId,
                    IsReleased = d.IsReleased,
                    ReleaseDate = d.ReleaseDate,
                    ReleasedByUserId = d.ReleasedByUserId,
                    ReleaseApplicationId = d.ReleaseApplicationId
                });
        }

        public async Task<List<DetainedLicenseDTO>>
            GetAllDetainedLicensesAsync()
        {
            return await GetDetainedLicensesQuery()
                .OrderBy(d => d.IsReleased)
                .ThenByDescending(d => d.DetainId)
                .ToListAsync();
        }

        public async Task<DetainedLicenseDTO?>
            GetDetainedLicenseByIDAsync(int detainID)
        {
            return await GetDetainedLicensesQuery()
                .FirstOrDefaultAsync(d => d.DetainId == detainID);
        }

        public async Task<DetainedLicenseDTO?>
            GetLastDetainedLicenseByLicenseIDAsync(int licenseID)
        {
            return await GetDetainedLicensesQuery()
                .Where(d => d.LicenseId == licenseID)
                .OrderByDescending(d => d.DetainId)
                .FirstOrDefaultAsync();
        }

        public async Task<bool> IsLicenseDetainedAsync(int licenseID)
        {
            return await _context.DetainedLicenses
                .AsNoTracking()
                .AnyAsync(d =>
                    d.LicenseId == licenseID &&
                    !d.IsReleased);
        }

        public async Task<(bool Success, string Message, int ID)>
            DetainLicenseAsync(DetainLicenseDTO dto)
        {
            if (dto == null ||
                dto.LicenseId <= 0 ||
                dto.CreatedByUserId <= 0 ||
                dto.FineFees < 0 ||
                dto.FineFees > 214748.3647m ||
                decimal.Round(dto.FineFees, 4) != dto.FineFees)
            {
                return (false, "Invalid detain data.", -1);
            }

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var license = await _context.Licenses
                    .AsNoTracking()
                    .FirstOrDefaultAsync(l =>
                        l.LicenseId == dto.LicenseId);

                if (license == null)
                    return (false, "License was not found.", -1);

                if (!license.IsActive)
                    return (false, "License is not active.", -1);

                bool isUserActive = await _context.Users
                    .AnyAsync(u =>
                        u.UserId == dto.CreatedByUserId &&
                        u.IsActive);

                if (!isUserActive)
                    return (false, "User does not exist or is not active.", -1);

                bool isAlreadyDetained =
                    await _context.DetainedLicenses
                        .AnyAsync(d =>
                            d.LicenseId == dto.LicenseId &&
                            !d.IsReleased);

                if (isAlreadyDetained)
                    return (false, "License is already detained.", -1);

                var detainedLicense = new DetainedLicense
                {
                    LicenseId = dto.LicenseId,
                    DetainDate = DateTime.Now,
                    FineFees = dto.FineFees,
                    CreatedByUserId = dto.CreatedByUserId,
                    IsReleased = false,
                    ReleaseDate = null,
                    ReleasedByUserId = null,
                    ReleaseApplicationId = null
                };

                await _context.DetainedLicenses
                    .AddAsync(detainedLicense);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (
                    true,
                    "License detained successfully.",
                    detainedLicense.DetainId
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return (false, "Failed to detain license.", -1);
            }
        }

        public async Task<ReleaseDetainedLicensePreviewDTO?>
            GetReleasePreviewAsync(int detainID)
        {
            var detainedLicense = await _context.DetainedLicenses
                .AsNoTracking()
                .Where(d => d.DetainId == detainID)
                .Select(d => new
                {
                    d.DetainId,
                    d.LicenseId,
                    d.DetainDate,
                    d.FineFees,
                    d.IsReleased
                })
                .FirstOrDefaultAsync();

            if (detainedLicense == null)
                return null;

            decimal? applicationFees = await _context.ApplicationTypes
                .AsNoTracking()
                .Where(a => a.ApplicationTypeId == 5)
                .Select(a => (decimal?)a.ApplicationFees)
                .FirstOrDefaultAsync();

            bool canRelease = true;
            string message = "License can be released.";

            if (detainedLicense.IsReleased)
            {
                canRelease = false;
                message = "License has already been released.";
            }
            else if (applicationFees == null)
            {
                canRelease = false;
                message = "Release application fees were not found.";
            }

            decimal fees = applicationFees ?? 0;

            return new ReleaseDetainedLicensePreviewDTO
            {
                DetainId = detainedLicense.DetainId,
                LicenseId = detainedLicense.LicenseId,
                DetainDate = detainedLicense.DetainDate,
                FineFees = detainedLicense.FineFees,
                ApplicationFees = fees,
                TotalFees = detainedLicense.FineFees + fees,
                CanRelease = canRelease,
                Message = message
            };
        }

        public async Task<ReleaseDetainedLicenseResultDTO>
            ReleaseDetainedLicenseAsync(ReleaseDetainedLicenseDTO dto)
        {
            if (dto == null ||
                dto.DetainId <= 0 ||
                dto.ReleasedByUserId <= 0)
            {
                return Failed("Invalid release data.");
            }

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync(
                        IsolationLevel.Serializable);

                var detainedLicense = await _context.DetainedLicenses
                    .Include(d => d.License)
                    .ThenInclude(l => l.Driver)
                    .FirstOrDefaultAsync(d =>
                        d.DetainId == dto.DetainId);

                if (detainedLicense == null)
                    return Failed("Detained license was not found.");

                if (detainedLicense.IsReleased)
                    return Failed("License has already been released.");

                bool isUserActive = await _context.Users
                    .AnyAsync(u =>
                        u.UserId == dto.ReleasedByUserId &&
                        u.IsActive);

                if (!isUserActive)
                    return Failed("User does not exist or is not active.");

                decimal? applicationFees = await _context.ApplicationTypes
                    .Where(a => a.ApplicationTypeId == 5)
                    .Select(a => (decimal?)a.ApplicationFees)
                    .FirstOrDefaultAsync();

                if (applicationFees == null)
                    return Failed("Release application fees were not found.");

                DateTime currentDate = DateTime.Now;

                var application = new Application
                {
                    ApplicantPersonId =
                        detainedLicense.License.Driver.PersonId,
                    ApplicationDate = currentDate,
                    ApplicationTypeId = 5,
                    ApplicationStatus = 3,
                    LastStatusDate = currentDate,
                    PaidFees = applicationFees.Value,
                    CreatedByUserId = dto.ReleasedByUserId
                };

                detainedLicense.IsReleased = true;
                detainedLicense.ReleaseDate = currentDate;
                detainedLicense.ReleasedByUserId = dto.ReleasedByUserId;
                detainedLicense.ReleaseApplication = application;

                await _context.Applications.AddAsync(application);

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return new ReleaseDetainedLicenseResultDTO(
                    true,
                    "Detained license released successfully.",
                    detainedLicense.DetainId,
                    application.ApplicationId,
                    detainedLicense.FineFees,
                    applicationFees.Value
                );
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return Failed("Failed to release detained license.");
            }
        }

        private ReleaseDetainedLicenseResultDTO Failed(string message)
        {
            return new ReleaseDetainedLicenseResultDTO(
                false,
                message,
                -1,
                -1,
                0,
                0
            );
        }
    }
}
