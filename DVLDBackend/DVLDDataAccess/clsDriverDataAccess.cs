
using DVLDDataAccess.Entities;
using DVLDShared.DTOs.Drivers;
using Microsoft.EntityFrameworkCore;

namespace DVLDDataAccess
{
    public class clsDriverDataAccess
    {
        private readonly DVLDContext _context;

        public clsDriverDataAccess(DVLDContext context)
        {
            _context = context;
        }

        public async Task<List<DriverListDTO>> GetAllDriversAsync()
        {
            try
            {
                return await _context.DriversViews
                    .AsNoTracking()
                    .OrderBy(d => d.FullName)
                    .Select(d => new DriverListDTO(
                        d.DriverId,
                        d.PersonId,
                        d.NationalNo,
                        d.FullName,
                        d.CreatedDate,
                        d.NumberOfActiveLicenses ?? 0
                    ))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return new List<DriverListDTO>();
            }
        }

        public async Task<DriverInfoDTO?> GetDriverInfoByDriverIDAsync(
            int driverID)
        {
            try
            {
                return await _context.Drivers
                    .AsNoTracking()
                    .Where(d => d.DriverId == driverID)
                    .Select(d => new DriverInfoDTO(
                        d.DriverId,
                        d.PersonId,
                        d.Person.NationalNo,
                        (
                            d.Person.FirstName + " " +
                            d.Person.SecondName + " " +
                            (d.Person.ThirdName ?? "") + " " +
                            d.Person.LastName
                        ).Trim(),
                        d.CreatedByUserId,
                        d.CreatedDate
                    ))
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return null;
            }
        }

        public async Task<DriverInfoDTO?> GetDriverInfoByPersonIDAsync(
            int personID)
        {
            try
            {
                return await _context.Drivers
                    .AsNoTracking()
                    .Where(d => d.PersonId == personID)
                    .Select(d => new DriverInfoDTO(
                        d.DriverId,
                        d.PersonId,
                        d.Person.NationalNo,
                        (
                            d.Person.FirstName + " " +
                            d.Person.SecondName + " " +
                            (d.Person.ThirdName ?? "") + " " +
                            d.Person.LastName
                        ).Trim(),
                        d.CreatedByUserId,
                        d.CreatedDate
                    ))
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return null;
            }
        }

        public async Task<List<LocalLicenseHistoryDTO>>
            GetDriverLicensesAsync(int driverID)
        {
            try
            {
                return await _context.Licenses
                    .AsNoTracking()
                    .Where(l => l.DriverId == driverID)
                    .OrderByDescending(l => l.IsActive)
                    .ThenByDescending(l => l.ExpirationDate)
                    .Select(l => new LocalLicenseHistoryDTO(
                        l.LicenseId,
                        l.ApplicationId,
                        l.LicenseClassNavigation.ClassName,
                        l.IssueDate,
                        l.ExpirationDate,
                        l.IsActive
                    ))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return new List<LocalLicenseHistoryDTO>();
            }
        }

        public async Task<List<InternationalLicenseHistoryDTO>>
            GetDriverInternationalLicensesAsync(int driverID)
        {
            try
            {
                return await _context.InternationalLicenses
                    .AsNoTracking()
                    .Where(l => l.DriverId == driverID)
                    .OrderByDescending(l => l.ExpirationDate)
                    .Select(l => new InternationalLicenseHistoryDTO(
                        l.InternationalLicenseId,
                        l.ApplicationId,
                        l.IssuedUsingLocalLicenseId,
                        l.IssueDate,
                        l.ExpirationDate,
                        l.IsActive
                    ))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);

                return new List<InternationalLicenseHistoryDTO>();
            }
        }
    }
}
